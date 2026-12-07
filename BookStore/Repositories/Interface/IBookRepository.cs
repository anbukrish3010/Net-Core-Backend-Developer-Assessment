using BookStore.Models;

namespace BookStore.Repositories.Interface
{
    public interface IBookRepository
    {
        Task<List<Book>> GetBooksByPublisherAsync();

        Task<List<Book>> GetBooksByAuthorAsync();

        Task<decimal> GetTotalPriceAsync();

        Task BulkInsertBooksAsync(List<Book> books);

        Task<List<Book>> GetBooksByPublisherSPAsync();

        Task<List<Book>> GetBooksByAuthorSPAsync();
    }
}
