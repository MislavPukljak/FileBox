using FileBox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FileBox.Infrastructure.Data.Configurations;

public class FolderConfiguration : IEntityTypeConfiguration<Folder>
{
    public void Configure(EntityTypeBuilder<Folder> builder)
    {
        builder.ToTable("folders");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(255).HasColumnName("name");

        builder.Property(x => x.ParentFolderId).HasColumnName("parent_folder_id");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.ModifiedAt).HasColumnName("modified_at");

        builder
            .HasOne(x => x.ParentFolder)
            .WithMany(x => x.SubFolders)
            .HasForeignKey(x => x.ParentFolderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ParentFolderId);
        builder.HasIndex(x => x.Name);
    }
}
