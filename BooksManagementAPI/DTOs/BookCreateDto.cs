using System.ComponentModel.DataAnnotations;

namespace BooksManagementAPI.DTOs {
    public class BookCreateDto {
        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Author { get; set; } = null!;
        [Range(1, int.MaxValue)]
        public int PublishedYear { get; set; }
    }
}
