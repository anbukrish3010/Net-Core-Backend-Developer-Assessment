using BookStore.DTOs;
using BookStore.Services.Interface;

namespace BookStore.Commands
{
    public class GetBooksByPublisherCommand
    {
        private readonly IBookService bookService;

        public GetBooksByPublisherCommand(IBookService bookService)
        {
            this.bookService = bookService;
        }

        public async Task<List<BookDto>> ExecuteAsync()
        {
            return (await bookService.GetBooksByPublisherAsync()).ToList();
        }
    }
}
