namespace WhyHub.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Audit;
using WhyHub.Domain.Auth;
using WhyHub.Domain.Chat;
using WhyHub.Domain.Files;
using WhyHub.Domain.Notes;
using WhyHub.Domain.Notifications;
using WhyHub.Domain.Spaces;
using WhyHub.Domain.Tasks;
using WhyHub.Domain.Users;
using WhyHub.SharedKernel.Entities;

public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<UserSecurityToken> UserSecurityTokens => Set<UserSecurityToken>();

    public DbSet<UserActivityEvent> UserActivityEvents => Set<UserActivityEvent>();

    public DbSet<Space> Spaces => Set<Space>();

    public DbSet<SpaceMember> SpaceMembers => Set<SpaceMember>();

    public DbSet<SpaceInvitation> SpaceInvitations => Set<SpaceInvitation>();

    public DbSet<Message> Messages => Set<Message>();

    public DbSet<MessageReadReceipt> MessageReadReceipts => Set<MessageReadReceipt>();

    public DbSet<Folder> Folders => Set<Folder>();

    public DbSet<FileItem> FileItems => Set<FileItem>();

    public DbSet<FileVersion> FileVersions => Set<FileVersion>();

    public DbSet<Note> Notes => Set<Note>();

    public DbSet<NoteVersion> NoteVersions => Set<NoteVersion>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public DbSet<ChainTransaction> ChainTransactions => Set<ChainTransaction>();

    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInformation()
    {
        var utcNow = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.SetCreated(utcNow);
                    break;
                case EntityState.Modified:
                    entry.Entity.SetUpdated(utcNow);
                    break;
            }
        }
    }
}
