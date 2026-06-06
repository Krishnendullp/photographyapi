using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CaptureCore.DATA.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CaptureCore.DATA.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        // Primary Key
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(100);
        builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(15);
        builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);

        builder.Property(x => x.Password).HasColumnName("password").HasMaxLength(255);
        builder.Property(x => x.Address).HasColumnName("address").HasMaxLength(255);
        builder.Property(x => x.Photo).HasColumnName("photo").HasMaxLength(255);

        builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(100).HasDefaultValue("Admin");
        builder.Property(x => x.CreatedOn).HasColumnName("created_on").HasColumnType("datetime")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
