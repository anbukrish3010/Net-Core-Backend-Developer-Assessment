using BookStore.DTOs;

namespace BookStore.Services.Interface
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetBooksByPublisherAsync();

        Task<IEnumerable<BookDto>> GetBooksByAuthorAsync();

        Task<decimal> GetTotalPricesync();

        Task BulkInsertBooksAsync(List<CreateBookDto> books);

        Task<List<BookDto>> GetBooksByPublisherSPAsync();

        Task<List<BookDto>> GetBooksByAuthorSPAsync();
    }
}
