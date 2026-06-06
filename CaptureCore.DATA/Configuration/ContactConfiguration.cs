using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CaptureCore.DATA.Entities;

namespace CaptureCore.DATA.Configuration
{
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.ToTable("contact_messages");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();

            builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(100);
            builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(150);

            builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(20);
            builder.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(200);
            builder.Property(x => x.Message).HasColumnName("message");

            builder.Property(x => x.CreatedBy).HasColumnName("created_by").HasMaxLength(100);
            builder.Property(x => x.CreatedOn).HasColumnName("created_on").HasColumnType("datetime")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}
