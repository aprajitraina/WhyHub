use sha2::{Digest, Sha256};

/// Computes a SHA-256 digest prefixed with `sha256:`.
pub fn sha256_prefixed(input: &[u8]) -> String {
    let digest = Sha256::digest(input);
    format!("sha256:{}", hex::encode(digest))
}

/// Hashes block header fields into a lowercase hex digest.
pub fn hash_block(index: u64, previous_hash: &str, timestamp: &str, transaction_hashes: &[String]) -> String {
    let mut hasher = Sha256::new();
    hasher.update(index.to_string().as_bytes());
    hasher.update(b"|");
    hasher.update(previous_hash.as_bytes());
    hasher.update(b"|");
    hasher.update(timestamp.as_bytes());
    hasher.update(b"|");
    hasher.update(transaction_hashes.join(",").as_bytes());
    sha256_prefixed(&hasher.finalize())
}

#[cfg(test)]
mod tests {
    use super::sha256_prefixed;

    #[test]
    fn sha256_prefixed_is_stable() {
        let hash = sha256_prefixed(b"hello");
        assert!(hash.starts_with("sha256:"));
        assert_eq!(hash.len(), "sha256:".len() + 64);
    }
}
