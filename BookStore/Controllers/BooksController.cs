using BookStore.Commands;
using BookStore.DTOs;
using BookStore.Services;
using BookStore.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : Controller
    {
        private readonly GetBooksByPublisherCommand publisherCommand;
        private readonly GetBooksByAuthorCommand authorCommand;
        private readonly GetTotalBookPriceCommand priceCommand;
        private readonly BulkInsertBooksCommand bulkInsertBooks;
        private readonly IBookService bookService;

        public BooksController(GetBooksByPublisherCommand publisherCommand,
            GetBooksByAuthorCommand authorCommand,
            GetTotalBookPriceCommand priceCommand,
            BulkInsertBooksCommand bulkInsertBooks,
            IBookService bookService)
        {
            this.publisherCommand = publisherCommand;
            this.authorCommand = authorCommand;
            this.priceCommand = priceCommand;
            this.bulkInsertBooks = bulkInsertBooks;
            this.bookService = bookService;
        }

        [Authorize]
        [HttpGet]
        [Route("publisher-sort")]
        public async Task<IActionResult> GetBooksByPublisher()
        {
            var books =
                await publisherCommand.ExecuteAsync();

            return Json(books);
        }

        [Authorize]
        [HttpGet]
        [Route("author-sort")]
        public async Task<IActionResult> GetBooksByAuthor()
        {
            var books =
                await authorCommand.ExecuteAsync();

            return Json(books);
        }

        [Authorize]
        [HttpGet]
        [Route("total-price")]
        public async Task<IActionResult> GetTotalPrice()
        {
            var total =
                await priceCommand.ExecuteAsync();

            return Json(total);
        }

        [Authorize]
        [HttpGet]
        [Route("publisher-sort-sp")]
        public async Task<IActionResult>
            GetBooksByPublisherSP()
        {
            var books =
                await bookService
                    .GetBooksByPublisherSPAsync();

            return Json(books);
        }

        [Authorize]
        [HttpGet]
        [Route("author-sort-sp")]
        public async Task<IActionResult>
            GetBooksByAuthorSP()
        {
            var books =
                await bookService
                    .GetBooksByAuthorSPAsync();

            return Json(books);
        }

        [Authorize]
        [HttpPost]
        [Route("bulk-insert")]
        public async Task<IActionResult>
            BulkInsert(
                [FromBody] List<CreateBookDto> books)
        {
            await bulkInsertBooks
                .ExecuteAsync(books);

            return Ok("Books inserted successfully.");
        }
    }
}
