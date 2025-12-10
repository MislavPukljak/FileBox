using FileBox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using File = FileBox.Domain.Entities.File;

namespace FileBox.Infrastructure.Data.Context;

public class FileBoxDbContext : DbContext
{
    public FileBoxDbContext(DbContextOptions<FileBoxDbContext> options)
        : base(options) { }

    public DbSet<File> Files => Set<File>();
    public DbSet<Folder> Folders => Set<Folder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FileBoxDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        var now = DateTime.UtcNow;
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(e => e.CreatedAt).CurrentValue = now;
                entry.Property(e => e.ModifiedAt).CurrentValue = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(e => e.CreatedAt).IsModified = false;
                entry.Property(e => e.ModifiedAt).CurrentValue = now;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }
}
