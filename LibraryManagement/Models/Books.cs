using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Books
    {
        [Key]
        public int? Id { get; set; }

        [Required]
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Display(Name = "Author Name")]
        public string? Author { get; set; }

        [Display(Name = "Category")]
        public string? Category { get; set; }

        [Display(Name = "Available Copies")]
        public int? AvailableCopies { get; set; }

        [Required]
        [Display(Name = "Total Copies")]
        public int TotalCopies { get; set; }
    }
}
