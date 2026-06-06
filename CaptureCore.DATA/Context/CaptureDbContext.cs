using CaptureCore.DATA.Entities;
using Microsoft.EntityFrameworkCore;

namespace CaptureCore.DATA.Context
{
    public class CaptureDbContext : DbContext
    {
        public CaptureDbContext(DbContextOptions<CaptureDbContext> options) : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; }

        public virtual DbSet<Categories> Categories { get; set; }

        public virtual DbSet<Gallery> Galleries { get; set; }

        public virtual DbSet<Blog> Blogs { get; set; }

        public virtual DbSet<Contact> Contacts { get; set; }    

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CaptureDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
            // Fluent API config (optional)

        }
    }
    
}
