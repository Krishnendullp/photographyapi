using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CaptureCore.DATA.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CaptureCore.DATA.Configuration;

public class BlogConfiguration : IEntityTypeConfiguration<Blog>
{
    public void Configure(EntityTypeBuilder<Blog> builder)
    {
        builder.ToTable("blogs");

        // Primary Key
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(x => x.CategoryId).HasColumnName("category_id");
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(200);
        builder.Property(x => x.Content).HasColumnName("content").HasColumnType("longtext");
        builder.Property(x => x.PostImage).HasColumnName("post_image").HasColumnType("longblob");
        builder.Property(x => x.CreatedOn).HasColumnName("created_on").HasColumnType("datetime")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP");
        // 🔗 Relation → Categories
        builder.HasOne(x => x.Categories).WithMany()
               .HasForeignKey(x => x.CategoryId).HasConstraintName("fK_blog_categories");
    }
}

