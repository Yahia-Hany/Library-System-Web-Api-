using Library_System__Web_Api_.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library_System__Web_Api_.Data
{

        public class ApplicationDbContext : DbContext
        {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }
            public DbSet<Author> Authors { get; set; }
            public DbSet<Borrower> Borrowers { get; set; }
            public DbSet<Loan> Loans { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Loan>()
                .HasKey(L => new { L.BookId, L.BorrowerId });
        }
    }
}
