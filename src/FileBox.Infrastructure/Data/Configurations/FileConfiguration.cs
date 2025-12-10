using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using File = FileBox.Domain.Entities.File;

namespace FileBox.Infrastructure.Data.Configurations;

public class FileConfiguration : IEntityTypeConfiguration<File>
{
    public void Configure(EntityTypeBuilder<File> builder)
    {
        builder.ToTable("files");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(255).HasColumnName("name");

        builder.Property(x => x.Extension).IsRequired().HasMaxLength(20).HasColumnName("extension");

        builder.Property(x => x.FolderId).HasColumnName("folder_id");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.ModifiedAt).HasColumnName("modified_at");

        builder
            .HasOne(x => x.Folder)
            .WithMany(x => x.Files)
            .HasForeignKey(x => x.FolderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.FolderId);
        builder.HasIndex(x => x.Extension);
        builder.HasIndex(x => x.Name);
    }
}
