using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        public DbSet<Books> Books { get; set; }
        public DbSet<Members> Members { get; set; }
        public DbSet<BorrowTransactions> BorrowTransactions { get; set; }
        public DbSet<FinePayments> FinePayments { get; set; }
        public DbSet<Dashboard> Dashboard { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dashboard>().HasNoKey();
            base.OnModelCreating(modelBuilder);
        }
    }
}
