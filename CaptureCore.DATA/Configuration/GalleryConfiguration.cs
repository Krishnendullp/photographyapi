using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CaptureCore.DATA.Entities;

namespace CaptureCore.DATA.Configuration;

public partial class GalleryConfiguration : IEntityTypeConfiguration<Gallery>
{
    public void Configure(EntityTypeBuilder<Gallery> builder)
    {
        builder.ToTable("photos");

        // Primary Key
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(x => x.CategoriesId).HasColumnName("categories_id");
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(150);
        builder.Property(x => x.Image).HasColumnName("image").HasColumnType("longblob");
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.Property(x => x.CreatedOn).HasColumnName("created_on").HasColumnType("datetime")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP"); ;

        // 🔗 Relation
        builder.HasOne(x => x.Category).WithMany()
            .HasForeignKey(x => x.CategoriesId).HasConstraintName("fK_gallery_categories");
    }

}
