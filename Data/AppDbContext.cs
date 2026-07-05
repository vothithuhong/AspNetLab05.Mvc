using AspNetLab05.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetLab05.Mvc.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books => Set<Book>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Author)
                .IsUnique();

            modelBuilder.Entity<Book>()
                .Property(b => b.RowVersion)
                .IsRowVersion();

            modelBuilder.Entity<Book>()
                .HasQueryFilter(b => !b.IsDeleted);
        }
    }
}