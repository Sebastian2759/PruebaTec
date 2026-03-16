using Domain.Entities;
using Domain.QueryModels.Activities;
using Domain.QueryModels.User;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Context;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<ActivityEntity> Activities => Set<ActivityEntity>();

    public DbSet<UserPagedRowModel> UserPagedRows => Set<UserPagedRowModel>();
    public DbSet<ActivityPagedRow> ActivityPagedRows => Set<ActivityPagedRow>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dbo");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<UserPagedRowModel>().HasNoKey();
        modelBuilder.Entity<ActivityPagedRow>().HasNoKey();

        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditMetadata();
        RegisterUserActivities();

        return await base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditMetadata();
        RegisterUserActivities();

        return base.SaveChanges();
    }

    private void ApplyAuditMetadata()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<UserEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;

                var originalIsDeleted = entry.OriginalValues.GetValue<bool>(nameof(UserEntity.IsDeleted));
                var currentIsDeleted = entry.CurrentValues.GetValue<bool>(nameof(UserEntity.IsDeleted));

                if (!originalIsDeleted && currentIsDeleted)
                {
                    entry.Entity.DeletedAt = utcNow;
                }
            }
        }
    }

    private void RegisterUserActivities()
    {
        var utcNow = DateTime.UtcNow;

        var userEntries = ChangeTracker.Entries<UserEntity>()
            .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified)
            .ToList();

        foreach (var entry in userEntries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.Activities.Add(new ActivityEntity
                {
                    CreateDate = utcNow,
                    Activity = "User created"
                });

                continue;
            }

            if (entry.State == EntityState.Modified)
            {
                var originalIsDeleted = entry.OriginalValues.GetValue<bool>(nameof(UserEntity.IsDeleted));
                var currentIsDeleted = entry.CurrentValues.GetValue<bool>(nameof(UserEntity.IsDeleted));

                var activityText = (!originalIsDeleted && currentIsDeleted)
                    ? "User deleted"
                    : "User updated";

                Activities.Add(new ActivityEntity
                {
                    UserId = entry.Entity.Id,
                    CreateDate = utcNow,
                    Activity = activityText
                });
            }
        }
    }

    internal void SetModified(object entity)
    {
        Entry(entity).State = EntityState.Modified;
    }
}