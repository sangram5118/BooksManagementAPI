namespace BooksManagementAPI.DTOs {
    public class BookReadDto {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public int PublishedYear { get; set; }
    }
}
