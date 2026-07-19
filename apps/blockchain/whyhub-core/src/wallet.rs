use ed25519_dalek::{Signer, SigningKey, Verifier, VerifyingKey};
use rand::rngs::OsRng;

use crate::error::ChainError;

/// Service signing wallet used to anchor audit transactions.
#[derive(Clone)]
pub struct ServiceWallet {
    signing_key: SigningKey,
}

impl ServiceWallet {
    /// Generates a fresh Ed25519 key pair.
    pub fn generate() -> Self {
        Self {
            signing_key: SigningKey::generate(&mut OsRng),
        }
    }

    /// Loads a wallet from a 32-byte seed encoded as hex.
    pub fn from_seed_hex(seed_hex: &str) -> Result<Self, ChainError> {
        let bytes = hex::decode(seed_hex.trim()).map_err(|error| {
            ChainError::InvalidSigningKey(format!("seed must be hex: {error}"))
        })?;

        if bytes.len() != 32 {
            return Err(ChainError::InvalidSigningKey(
                "seed must decode to 32 bytes".to_string(),
            ));
        }

        let mut seed = [0_u8; 32];
        seed.copy_from_slice(&bytes);

        Ok(Self {
            signing_key: SigningKey::from_bytes(&seed),
        })
    }

    /// Signs arbitrary bytes and returns a lowercase hex signature.
    pub fn sign_hex(&self, message: &[u8]) -> String {
        let signature = self.signing_key.sign(message);
        hex::encode(signature.to_bytes())
    }

    /// Returns the public key as lowercase hex.
    pub fn public_key_hex(&self) -> String {
        let verifying_key: VerifyingKey = self.signing_key.verifying_key();
        hex::encode(verifying_key.to_bytes())
    }

    /// Verifies a hex signature for the provided message.
    pub fn verify_hex(&self, message: &[u8], signature_hex: &str) -> Result<(), ChainError> {
        let signature_bytes = hex::decode(signature_hex).map_err(|_| {
            ChainError::InvalidSignature("signature must be hex".to_string())
        })?;

        let signature = ed25519_dalek::Signature::from_slice(&signature_bytes)
            .map_err(|_| ChainError::InvalidSignature("invalid signature bytes".to_string()))?;

        self.signing_key
            .verifying_key()
            .verify_strict(message, &signature)
            .map_err(|_| ChainError::InvalidSignature("signature mismatch".to_string()))
    }
}

#[cfg(test)]
mod tests {
    use super::ServiceWallet;

    #[test]
    fn sign_and_verify_round_trip() {
        let wallet = ServiceWallet::generate();
        let message = b"sha256:abc123";
        let signature = wallet.sign_hex(message);

        wallet.verify_hex(message, &signature).expect("valid signature");
    }
}
