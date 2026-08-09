using System.ComponentModel.DataAnnotations;

namespace LibraryBooks.Models
{
    public class Book
    {
        public Book()
        {
            
        }

        public Guid Id{ get; set; }

        [Required(ErrorMessage = "The book title is a required field.")]
        [MaxLength(100, ErrorMessage = "The book title cannot exceed 100 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "The book author is a required field.")]
        [MaxLength(200, ErrorMessage = "The book author cannot exceed 200 characters.")]
        public string Author { get; set; }

        [Required(ErrorMessage = "The book description is a required field.")]
        [MaxLength(2000, ErrorMessage = "The book description cannot exceed 2000 characters.")]
        public string Description { get; set; }
    }
}
