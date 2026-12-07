using AutoMapper;
using BookStore.DTOs;
using BookStore.Models;
using BookStore.Repositories.Interface;
using BookStore.Services.Interface;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace BookStore.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository repository;
        private readonly ILogger<BookService> logger;
        private readonly IMapper mapper;

        public BookService(IBookRepository repository,ILogger<BookService> logger, IMapper mapper)
        {
            this.repository = repository;
            this.logger = logger;
            this.mapper = mapper;
        }

        

        public async Task BulkInsertBooksAsync(List<CreateBookDto> books)
        {
            try
            {
                logger.LogInformation($"Bulk inserting {books.Count} books");

                var entities = mapper.Map<List<Book>>(books);

                await repository.BulkInsertBooksAsync(entities);

                logger.LogInformation("Bulk insert completed successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred during bulk insert");
                throw;
            }
        }

        public async Task<IEnumerable<BookDto>> GetBooksByAuthorAsync()
        {
            try
            {
                logger.LogInformation("Getting books sorted by Author");

                var books = await repository.GetBooksByAuthorAsync();

                logger.LogInformation($"Retrieved {books.Count} books successfully");

                return mapper.Map<List<BookDto>>(books);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while getting books by author");
                throw;
            }
        }

        public async Task<IEnumerable<BookDto>> GetBooksByPublisherAsync()
        {
            try
            {
                logger.LogInformation("Getting books by Publisher");
                var books = await repository.GetBooksByPublisherAsync();
                return mapper.Map<List<BookDto>>(books);
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Error occurred while getting books by Publisher");
                throw;
            }

        }

        public async Task<decimal> GetTotalPricesync()
        {
            try
            {
                logger.LogInformation("Calculating total price of books");

                var total = await repository.GetTotalPriceAsync();

                logger.LogInformation($"Total price calculated: {total}");

                return total;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while calculating total price");
                throw;
            }
        }

        public async Task<List<BookDto>> GetBooksByPublisherSPAsync()
        {
            try
            {
                logger.LogInformation("Getting books by publisher using stored procedure");

                var books = await repository.GetBooksByPublisherSPAsync();

                logger.LogInformation($"Retrieved {books.Count} books from stored procedure");

                return mapper.Map<List<BookDto>>(books);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while getting books by publisher using stored procedure");
                throw;
            }
        }

        public async Task<List<BookDto>> GetBooksByAuthorSPAsync()
        {
            try
            {
                logger.LogInformation("Getting books by author using stored procedure");

                var books = await repository.GetBooksByAuthorSPAsync();

                logger.LogInformation($"Retrieved {books.Count} books from stored procedure");

                return mapper.Map<List<BookDto>>(books);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,"Error occurred while getting books by author using stored procedure");
                throw;
            }
        }
    }
}
