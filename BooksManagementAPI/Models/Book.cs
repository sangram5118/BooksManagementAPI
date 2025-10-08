using System.ComponentModel.DataAnnotations;

namespace BooksManagementAPI.Models {
    public class Book {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string Author { get; set; } = null!;

        [Range(1, int.MaxValue)]
        public int PublishedYear { get; set; }
    }
}
