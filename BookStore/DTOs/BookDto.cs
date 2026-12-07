namespace BookStore.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }

        public string Publisher { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string AuthorFirstName { get; set; } = string.Empty;

        public string AuthorLastName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string City { get; set; } = string.Empty;

        public int PublicationYear { get; set; }

        public string MLACitation { get; set; } = string.Empty;

        public string ChicagoCitation { get; set; } = string.Empty;
    }
}
