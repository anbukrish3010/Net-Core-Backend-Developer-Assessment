using BookStore.Data;
using BookStore.Models;
using BookStore.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext dbContext;

        public BookRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task BulkInsertBooksAsync(List<Book> books)
        {
            await dbContext.Books.AddRangeAsync(books);
            await dbContext.SaveChangesAsync();
        }

        public async Task<List<Book>> GetBooksByAuthorAsync()
        {
            return await dbContext.Books
                .OrderBy(x => x.AuthorLastName)
                .ThenBy(x => x.AuthorFirstName)
                .ThenBy(x => x.Title)
                .ToListAsync();
        }

        public async Task<List<Book>> GetBooksByAuthorSPAsync()
        {
            return await dbContext.Books
                 .FromSqlRaw("EXEC USP_GetBooksByAuthor")
                 .ToListAsync();
        }

        public async Task<List<Book>> GetBooksByPublisherAsync()
        {
            return await dbContext.Books
                .OrderBy(x => x.Publisher)
                .ThenBy(x => x.AuthorLastName)
                .ThenBy(x => x.AuthorFirstName)
                .ThenBy(x => x.Title)
                .ToListAsync();
        }

        public async Task<List<Book>> GetBooksByPublisherSPAsync()
        {
            return await dbContext.Books
                 .FromSqlRaw("EXEC USP_GetBooksByPublisher")
                 .ToListAsync();
        }

        public async Task<decimal> GetTotalPriceAsync()
        {
            return await dbContext.Books.SumAsync(x => x.Price);
        }
    }
}
