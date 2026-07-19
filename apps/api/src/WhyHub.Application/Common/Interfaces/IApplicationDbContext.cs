namespace WhyHub.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using WhyHub.Domain.Audit;
using WhyHub.Domain.Auth;
using WhyHub.Domain.Chat;
using WhyHub.Domain.Files;
using WhyHub.Domain.Notes;
using WhyHub.Domain.Notifications;
using WhyHub.Domain.Spaces;
using WhyHub.Domain.Tasks;
using WhyHub.Domain.Users;

/// <summary>
/// Application database abstraction implemented by EF Core in Infrastructure.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }

    DbSet<RefreshToken> RefreshTokens { get; }

    DbSet<UserSecurityToken> UserSecurityTokens { get; }

    DbSet<UserActivityEvent> UserActivityEvents { get; }

    DbSet<Space> Spaces { get; }

    DbSet<SpaceMember> SpaceMembers { get; }

    DbSet<SpaceInvitation> SpaceInvitations { get; }

    DbSet<Message> Messages { get; }

    DbSet<MessageReadReceipt> MessageReadReceipts { get; }

    DbSet<Folder> Folders { get; }

    DbSet<FileItem> FileItems { get; }

    DbSet<FileVersion> FileVersions { get; }

    DbSet<Note> Notes { get; }

    DbSet<NoteVersion> NoteVersions { get; }

    DbSet<TaskItem> Tasks { get; }

    DbSet<AuditEvent> AuditEvents { get; }

    DbSet<OutboxMessage> OutboxMessages { get; }

    DbSet<ChainTransaction> ChainTransactions { get; }

    DbSet<Notification> Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
