namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Explorer.Dtos;

/// <summary>
/// Blockchain explorer endpoints proxied to the anchoring service.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/explorer")]
public sealed class ExplorerController : ControllerBase
{
    private readonly IBlockchainClient _blockchainClient;

    public ExplorerController(IBlockchainClient blockchainClient) => _blockchainClient = blockchainClient;

    [HttpGet("blocks")]
    [ProducesResponseType(typeof(PagedResult<BlockchainBlockSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BlockchainBlockSummaryDto>>> ListBlocks(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await _blockchainClient.ListBlocksAsync(page, pageSize, cancellationToken));

    [HttpGet("blocks/{hash}")]
    [ProducesResponseType(typeof(BlockchainBlockDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BlockchainBlockDetailDto>> GetBlock(
        string hash,
        CancellationToken cancellationToken = default) =>
        Ok(await _blockchainClient.GetBlockByHashAsync(hash, cancellationToken));

    [HttpGet("transactions/{transactionId}")]
    [ProducesResponseType(typeof(BlockchainTransactionDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BlockchainTransactionDto>> GetTransaction(
        string transactionId,
        CancellationToken cancellationToken = default) =>
        Ok(await _blockchainClient.GetTransactionAsync(transactionId, cancellationToken));

    [HttpPost("verify")]
    [ProducesResponseType(typeof(BlockchainVerifyResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BlockchainVerifyResultDto>> Verify(
        [FromBody] VerifyContentHashRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _blockchainClient.VerifyContentHashAsync(request.ContentHash, cancellationToken);
        return Ok(new BlockchainVerifyResultDto(
            result.Valid,
            result.TxId,
            result.BlockHash,
            result.Signature));
    }
}

public sealed record VerifyContentHashRequest(string ContentHash);
