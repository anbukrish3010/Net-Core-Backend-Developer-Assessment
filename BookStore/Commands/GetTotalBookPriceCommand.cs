using BookStore.Services.Interface;

namespace BookStore.Commands
{
    public class GetTotalBookPriceCommand 
    {
        private readonly IBookService bookService;

        public GetTotalBookPriceCommand(IBookService bookService)
        {
            this.bookService = bookService;
        }
        public async Task<decimal> ExecuteAsync()
        {
            return await bookService.GetTotalPricesync();
        }
    }
}
