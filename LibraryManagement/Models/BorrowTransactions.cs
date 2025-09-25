using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class BorrowTransactions
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Book")]
        public int BookId { get; set; }
        public Books? Book { get; set; }

        [Required]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        public Members? Member { get; set; }

        [Required]
        [Display(Name = "Borrow Date")]
        [DataType(DataType.Date)]
        public DateTime? BorrowDate { get; set; }

        [Required]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }  // added

        [Display(Name = "Fine Amount")]
        public decimal FineAmount { get; set; }
    }
}
