namespace BookStore.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Publisher { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string AuthorFirstName { get; set; } = string.Empty;

        public string AuthorLastName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string City { get; set; } = string.Empty;

        public int PublicationYear { get; set; }

        public string MLACitation =>
            $"{AuthorLastName},{AuthorFirstName}. {Title}.{Publisher},{PublicationYear}.";

        public string ChicagoCitation =>
            $"{AuthorLastName},{AuthorFirstName}. {Title}. {City}: {Publisher}, {PublicationYear}.";
    }
}
