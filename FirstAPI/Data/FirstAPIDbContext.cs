using FirstAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Data
{
    public class FirstAPIDbContext : DbContext
    {
        public FirstAPIDbContext(DbContextOptions<FirstAPIDbContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", Author = "George Orwell", YearPublished = 1949 },
                new Book { Id = 2, Title = "To Kill a Mocking bird", Author = "Harper Lee", YearPublished = 1960 },
                new Book { Id = 3, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 }
            );
        }
    }
}
