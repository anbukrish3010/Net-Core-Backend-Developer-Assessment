using BookStore.DTOs;
using BookStore.Services.Interface;

namespace BookStore.Commands
{
    public class GetBooksByAuthorCommand
    {
        private readonly IBookService bookService;

        public GetBooksByAuthorCommand(IBookService bookService)
        {
            this.bookService = bookService;
        }
        public async Task<List<BookDto>> ExecuteAsync()
        {
            return (await bookService.GetBooksByAuthorAsync()).ToList();
        }
    }
}
