using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base (options)
        {
            
        }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(300);

                entity.Property(x => x.Publisher)
                .IsRequired()
                .HasMaxLength(200);

                entity.Property(x => x.AuthorFirstName)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(x => x.AuthorLastName)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(x => x.Price)
                .HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Publisher = "Penguin Random House",
                    Title = "Clean Code",
                    AuthorFirstName = "Robert",
                    AuthorLastName = "Martin",
                    Price = 45.00m,
                    City = "New York",
                    PublicationYear = 2008
                },
                new Book
                {
                    Id = 2,
                    Publisher = "Manning",
                    Title = "Microservices Patterns",
                    AuthorFirstName = "Chris",
                    AuthorLastName = "Richardson",
                    Price = 50.00m,
                    City = "New York",
                    PublicationYear = 2018
                }
            );
        }
    }
}
