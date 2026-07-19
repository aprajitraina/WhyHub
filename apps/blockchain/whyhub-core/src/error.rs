use thiserror::Error;

/// Errors produced by chain operations.
#[derive(Debug, Error)]
pub enum ChainError {
    #[error("block not found: {0}")]
    BlockNotFound(String),

    #[error("transaction not found: {0}")]
    TransactionNotFound(String),

    #[error("content hash not found: {0}")]
    ContentHashNotFound(String),

    #[error("invalid signing key: {0}")]
    InvalidSigningKey(String),

    #[error("invalid signature for transaction {0}")]
    InvalidSignature(String),

    #[error("chain integrity check failed at block {0}")]
    IntegrityFailure(u64),
}
