FROM rust:1-bookworm AS build
WORKDIR /app
COPY apps/blockchain/ .
RUN cargo build --release -p whyhub-api

FROM debian:bookworm-slim AS final
RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/target/release/whyhub-api /usr/local/bin/whyhub-api
EXPOSE 8081
ENV WHYHUB_CHAIN_PORT=8081
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD curl -f http://localhost:8081/health || exit 1
ENTRYPOINT ["whyhub-api"]
