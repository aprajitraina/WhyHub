use std::net::SocketAddr;
use std::sync::Arc;

use axum::extract::{Path, Query, State};
use axum::http::StatusCode;
use axum::routing::{get, post};
use axum::{Json, Router};
use serde::{Deserialize, Serialize};
use tracing::info;
use whyhub_core::{AnchorResult, Block, Chain, PagedBlocks, ServiceWallet, VerifyResult};

#[derive(Clone)]
struct AppState {
    chain: Arc<Chain>,
}

#[derive(Debug, Deserialize)]
struct SubmitTransactionRequest {
    content_hash: String,
    #[serde(default)]
    metadata: serde_json::Value,
}

#[derive(Debug, Deserialize)]
struct VerifyRequest {
    content_hash: String,
}

#[derive(Debug, Deserialize)]
struct ListBlocksQuery {
    #[serde(default = "default_page")]
    page: u64,
    #[serde(default = "default_page_size")]
    page_size: u64,
}

fn default_page() -> u64 {
    1
}

fn default_page_size() -> u64 {
    20
}

#[derive(Debug, Serialize)]
struct ErrorResponse {
    error: String,
}

#[tokio::main]
async fn main() {
    tracing_subscriber::fmt()
        .with_env_filter(
            tracing_subscriber::EnvFilter::try_from_default_env()
                .unwrap_or_else(|_| "whyhub_api=info,tower_http=info".into()),
        )
        .init();

    let wallet = match std::env::var("WHYHUB_CHAIN_SIGNING_SEED_HEX") {
        Ok(seed_hex) => ServiceWallet::from_seed_hex(&seed_hex).expect("valid signing seed"),
        Err(_) => {
            tracing::warn!("WHYHUB_CHAIN_SIGNING_SEED_HEX not set; using ephemeral dev key");
            ServiceWallet::generate()
        }
    };
    let chain = Arc::new(Chain::new(wallet));
    let state = AppState { chain };

    let app = Router::new()
        .route("/health", get(health))
        .route("/api/v1/chain/transactions", post(submit_transaction))
        .route("/api/v1/chain/transactions/{id}", get(get_transaction))
        .route("/api/v1/chain/verify", post(verify))
        .route("/api/v1/explorer/blocks", get(list_blocks))
        .route("/api/v1/explorer/blocks/{hash}", get(get_block))
        .route("/api/v1/explorer/transactions/{id}", get(get_explorer_transaction))
        .route("/api/v1/explorer/verify", post(verify))
        .with_state(state);

    let port: u16 = std::env::var("WHYHUB_CHAIN_PORT")
        .ok()
        .and_then(|value| value.parse().ok())
        .unwrap_or(8081);

    let address = SocketAddr::from(([0, 0, 0, 0], port));
    info!(%address, "WhyHub blockchain service listening");

    let listener = tokio::net::TcpListener::bind(address)
        .await
        .expect("bind listener");
    axum::serve(listener, app).await.expect("serve");
}

async fn health() -> StatusCode {
    StatusCode::OK
}

async fn submit_transaction(
    State(state): State<AppState>,
    Json(request): Json<SubmitTransactionRequest>,
) -> Result<Json<AnchorResult>, (StatusCode, Json<ErrorResponse>)> {
    state
        .chain
        .anchor(request.content_hash, request.metadata)
        .map(Json)
        .map_err(|error| {
            (
                StatusCode::BAD_REQUEST,
                Json(ErrorResponse {
                    error: error.to_string(),
                }),
            )
        })
}

async fn get_transaction(
    State(state): State<AppState>,
    Path(id): Path<String>,
) -> Result<Json<whyhub_core::Transaction>, (StatusCode, Json<ErrorResponse>)> {
    state.chain.get_transaction(&id).map(Json).map_err(|error| {
        (
            StatusCode::NOT_FOUND,
            Json(ErrorResponse {
                error: error.to_string(),
            }),
        )
    })
}

async fn verify(
    State(state): State<AppState>,
    Json(request): Json<VerifyRequest>,
) -> Json<VerifyResult> {
    Json(state.chain.verify_content_hash(&request.content_hash))
}

async fn list_blocks(
    State(state): State<AppState>,
    Query(query): Query<ListBlocksQuery>,
) -> Json<PagedBlocks> {
    Json(state.chain.list_blocks(query.page, query.page_size))
}

async fn get_block(
    State(state): State<AppState>,
    Path(hash): Path<String>,
) -> Result<Json<Block>, (StatusCode, Json<ErrorResponse>)> {
    state.chain.get_block_by_hash(&hash).map(Json).map_err(|error| {
        (
            StatusCode::NOT_FOUND,
            Json(ErrorResponse {
                error: error.to_string(),
            }),
        )
    })
}

async fn get_explorer_transaction(
    State(state): State<AppState>,
    Path(id): Path<String>,
) -> Result<Json<whyhub_core::Transaction>, (StatusCode, Json<ErrorResponse>)> {
    get_transaction(State(state), Path(id)).await
}
