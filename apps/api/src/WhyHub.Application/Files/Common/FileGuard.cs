namespace WhyHub.Application.Files.Common;

using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Files;

internal static class FileGuard
{
    public static async Task<Folder> GetActiveFolderAsync(
        IApplicationDbContext dbContext,
        Guid spaceId,
        Guid folderId,
        CancellationToken cancellationToken)
    {
        var folder = await dbContext.Folders
            .FirstOrDefaultAsync(
                item => item.Id == folderId && item.SpaceId == spaceId && item.DeletedAt == null,
                cancellationToken);

        return folder ?? throw new NotFoundAppException("Folder was not found.");
    }

    public static async Task<FileItem> GetActiveFileAsync(
        IApplicationDbContext dbContext,
        Guid spaceId,
        Guid fileId,
        CancellationToken cancellationToken)
    {
        var file = await dbContext.FileItems
            .FirstOrDefaultAsync(
                item => item.Id == fileId && item.SpaceId == spaceId && item.DeletedAt == null,
                cancellationToken);

        return file ?? throw new NotFoundAppException("File was not found.");
    }

    public static async Task ValidateFolderReferenceAsync(
        IApplicationDbContext dbContext,
        Guid spaceId,
        Guid? folderId,
        CancellationToken cancellationToken)
    {
        if (folderId is null)
        {
            return;
        }

        await GetActiveFolderAsync(dbContext, spaceId, folderId.Value, cancellationToken);
    }
}
