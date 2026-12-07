namespace BookStore.DTOs
{
    public class BulkInsertBookDto
    {
        public List<CreateBookDto> Books { get; set; } = new();
    }
}
