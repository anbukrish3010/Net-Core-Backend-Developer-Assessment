using BookStore.DTOs;
using BookStore.Services;
using BookStore.Services.Interface;

namespace BookStore.Commands
{
    public class BulkInsertBooksCommand
    {
        private readonly IBookService bookService;

        public BulkInsertBooksCommand(IBookService bookService)
        {
            this.bookService = bookService;
        }

        public async Task ExecuteAsync(
       List<CreateBookDto> books)
        {
            await bookService
                .BulkInsertBooksAsync(books);
        }

    }
}
