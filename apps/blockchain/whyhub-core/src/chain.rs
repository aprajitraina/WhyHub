use std::collections::HashMap;
use std::sync::RwLock;

use chrono::Utc;
use serde::{Deserialize, Serialize};
use serde_json::Value;

use crate::crypto::hash_block;
use crate::error::ChainError;
use crate::transaction::{AnchorResult, Transaction, VerifyResult};
use crate::wallet::ServiceWallet;

/// Summary view of a block for explorer listings.
#[derive(Debug, Clone, Serialize, Deserialize, PartialEq, Eq)]
pub struct BlockSummary {
    pub index: u64,
    pub hash: String,
    pub previous_hash: String,
    pub timestamp: String,
    pub transaction_count: u64,
}

/// Paginated block list for the explorer API.
#[derive(Debug, Clone, Serialize, Deserialize, PartialEq, Eq)]
pub struct PagedBlocks {
    pub items: Vec<BlockSummary>,
    pub page: u64,
    pub page_size: u64,
    pub total_count: u64,
}

/// Immutable append-only block in the audit chain.
#[derive(Debug, Clone, Serialize, Deserialize, PartialEq, Eq)]
pub struct Block {
    pub index: u64,
    pub previous_hash: String,
    pub hash: String,
    pub timestamp: String,
    pub transactions: Vec<Transaction>,
}

/// In-memory audit chain used by the v1 anchoring node.
pub struct Chain {
    wallet: ServiceWallet,
    blocks: RwLock<Vec<Block>>,
    by_content_hash: RwLock<HashMap<String, String>>,
    by_tx_id: RwLock<HashMap<String, Transaction>>,
}

impl Chain {
    /// Creates a new chain with a genesis block.
    pub fn new(wallet: ServiceWallet) -> Self {
        let genesis = Block {
            index: 0,
            previous_hash: "0".to_string(),
            hash: hash_block(0, "0", "1970-01-01T00:00:00Z", &[]),
            timestamp: "1970-01-01T00:00:00Z".to_string(),
            transactions: Vec::new(),
        };

        Self {
            wallet,
            blocks: RwLock::new(vec![genesis]),
            by_content_hash: RwLock::new(HashMap::new()),
            by_tx_id: RwLock::new(HashMap::new()),
        }
    }

    /// Anchors a content hash on chain. Idempotent by content hash.
    pub fn anchor(&self, content_hash: String, metadata: Value) -> Result<AnchorResult, ChainError> {
        if let Some(existing_id) = self.by_content_hash.read().expect("lock").get(&content_hash) {
            let transaction = self
                .by_tx_id
                .read()
                .expect("lock")
                .get(existing_id)
                .cloned()
                .ok_or_else(|| ChainError::TransactionNotFound(existing_id.clone()))?;

            return Ok(AnchorResult {
                tx_id: transaction.id,
                block_hash: transaction.block_hash,
                content_hash: transaction.content_hash,
                signature: transaction.signature,
                anchored_at: transaction.anchored_at,
            });
        }

        let anchored_at = Utc::now();
        let timestamp = anchored_at.to_rfc3339();

        let mut blocks = self.blocks.write().expect("lock");
        let previous_block = blocks
            .last()
            .ok_or_else(|| ChainError::IntegrityFailure(0))?;

        let block_hash = hash_block(previous_block.index + 1, &previous_block.hash, &timestamp, &[content_hash.clone()]);
        let transaction = Transaction::create(
            &self.wallet,
            content_hash.clone(),
            metadata,
            block_hash.clone(),
            anchored_at,
        );

        let block = Block {
            index: previous_block.index + 1,
            previous_hash: previous_block.hash.clone(),
            hash: block_hash,
            timestamp,
            transactions: vec![transaction.clone()],
        };

        blocks.push(block);
        drop(blocks);

        self.by_content_hash
            .write()
            .expect("lock")
            .insert(content_hash.clone(), transaction.id.clone());
        self.by_tx_id
            .write()
            .expect("lock")
            .insert(transaction.id.clone(), transaction.clone());

        Ok(AnchorResult {
            tx_id: transaction.id,
            block_hash: transaction.block_hash,
            content_hash,
            signature: transaction.signature,
            anchored_at: transaction.anchored_at,
        })
    }

    /// Returns a transaction by identifier.
    pub fn get_transaction(&self, tx_id: &str) -> Result<Transaction, ChainError> {
        self.by_tx_id
            .read()
            .expect("lock")
            .get(tx_id)
            .cloned()
            .ok_or_else(|| ChainError::TransactionNotFound(tx_id.to_string()))
    }

    /// Returns a block by hash.
    pub fn get_block_by_hash(&self, block_hash: &str) -> Result<Block, ChainError> {
        let blocks = self.blocks.read().expect("lock");
        blocks
            .iter()
            .find(|block| block.hash == block_hash)
            .cloned()
            .ok_or_else(|| ChainError::BlockNotFound(block_hash.to_string()))
    }

    /// Lists blocks newest-first for the explorer API.
    pub fn list_blocks(&self, page: u64, page_size: u64) -> PagedBlocks {
        let page = page.max(1);
        let page_size = page_size.clamp(1, 100);
        let blocks = self.blocks.read().expect("lock");
        let total_count = blocks.len() as u64;
        let skip = (page - 1).saturating_mul(page_size) as usize;

        let items = blocks
            .iter()
            .rev()
            .skip(skip)
            .take(page_size as usize)
            .map(|block| BlockSummary {
                index: block.index,
                hash: block.hash.clone(),
                previous_hash: block.previous_hash.clone(),
                timestamp: block.timestamp.clone(),
                transaction_count: block.transactions.len() as u64,
            })
            .collect();

        PagedBlocks {
            items,
            page,
            page_size,
            total_count,
        }
    }

    /// Verifies a content hash exists on chain with a valid signature.
    pub fn verify_content_hash(&self, content_hash: &str) -> VerifyResult {
        let transaction = self
            .by_content_hash
            .read()
            .expect("lock")
            .get(content_hash)
            .and_then(|tx_id| self.by_tx_id.read().expect("lock").get(tx_id).cloned());

        let Some(transaction) = transaction else {
            return VerifyResult {
                valid: false,
                tx_id: None,
                block_hash: None,
                signature: None,
            };
        };

        let valid = transaction.verify_signature(&self.wallet).is_ok();

        VerifyResult {
            valid,
            tx_id: Some(transaction.id),
            block_hash: Some(transaction.block_hash),
            signature: Some(transaction.signature),
        }
    }

    /// Validates hash-chain integrity across all blocks.
    pub fn validate_integrity(&self) -> Result<(), ChainError> {
        let blocks = self.blocks.read().expect("lock");

        for window in blocks.windows(2) {
            let previous = &window[0];
            let current = &window[1];

            if current.previous_hash != previous.hash {
                return Err(ChainError::IntegrityFailure(current.index));
            }

            let tx_hashes: Vec<String> = current
                .transactions
                .iter()
                .map(|transaction| transaction.content_hash.clone())
                .collect();

            let expected_hash = hash_block(current.index, &current.previous_hash, &current.timestamp, &tx_hashes);
            if expected_hash != current.hash {
                return Err(ChainError::IntegrityFailure(current.index));
            }

            for transaction in &current.transactions {
                transaction.verify_signature(&self.wallet)?;
            }
        }

        Ok(())
    }
}

#[cfg(test)]
mod tests {
    use serde_json::json;

    use super::Chain;
    use crate::wallet::ServiceWallet;

    #[test]
    fn anchor_is_idempotent_by_content_hash() {
        let chain = Chain::new(ServiceWallet::generate());
        let metadata = json!({ "action": "file.uploaded" });

        let first = chain
            .anchor("sha256:abc".to_string(), metadata.clone())
            .expect("anchor");
        let second = chain
            .anchor("sha256:abc".to_string(), metadata)
            .expect("anchor again");

        assert_eq!(first.tx_id, second.tx_id);
        assert!(chain.validate_integrity().is_ok());
    }

    #[test]
    fn verify_detects_missing_hash() {
        let chain = Chain::new(ServiceWallet::generate());
        let result = chain.verify_content_hash("sha256:missing");
        assert!(!result.valid);
    }

    #[test]
    fn list_blocks_returns_newest_first() {
        let chain = Chain::new(ServiceWallet::generate());
        chain
            .anchor("sha256:first".to_string(), json!({}))
            .expect("anchor");
        chain
            .anchor("sha256:second".to_string(), json!({}))
            .expect("anchor");

        let page = chain.list_blocks(1, 10);
        assert_eq!(page.total_count, 3);
        assert!(page.items[0].index >= page.items[1].index);
    }
}
