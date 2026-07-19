use chrono::{DateTime, Utc};
use serde::{Deserialize, Serialize};
use serde_json::Value;
use uuid::Uuid;

use crate::error::ChainError;
use crate::wallet::ServiceWallet;

/// Anchored audit transaction stored on the chain.
#[derive(Debug, Clone, Serialize, Deserialize, PartialEq, Eq)]
pub struct Transaction {
    pub id: String,
    pub content_hash: String,
    pub metadata: Value,
    pub signature: String,
    pub block_hash: String,
    pub anchored_at: DateTime<Utc>,
}

/// Result returned when a transaction is anchored.
#[derive(Debug, Clone, Serialize, Deserialize, PartialEq, Eq)]
pub struct AnchorResult {
    pub tx_id: String,
    pub block_hash: String,
    pub content_hash: String,
    pub signature: String,
    pub anchored_at: DateTime<Utc>,
}

/// Verification result for a content hash.
#[derive(Debug, Clone, Serialize, Deserialize, PartialEq, Eq)]
pub struct VerifyResult {
    pub valid: bool,
    pub tx_id: Option<String>,
    pub block_hash: Option<String>,
    pub signature: Option<String>,
}

impl Transaction {
    /// Creates a signed transaction for the provided content hash.
    pub fn create(
        wallet: &ServiceWallet,
        content_hash: String,
        metadata: Value,
        block_hash: String,
        anchored_at: DateTime<Utc>,
    ) -> Self {
        let signature = wallet.sign_hex(content_hash.as_bytes());

        Self {
            id: Uuid::new_v4().to_string(),
            content_hash,
            metadata,
            signature,
            block_hash,
            anchored_at,
        }
    }

    /// Verifies the transaction signature against the service wallet.
    pub fn verify_signature(&self, wallet: &ServiceWallet) -> Result<(), ChainError> {
        wallet.verify_hex(self.content_hash.as_bytes(), &self.signature)
    }
}
