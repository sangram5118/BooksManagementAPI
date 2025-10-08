using System.ComponentModel.DataAnnotations;

namespace BooksManagementAPI.Model
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }
        public required string Title { get; set; }
        public required string Author { get; set; }
        public DateTime PublishedYear { get; set; }
    }
}
