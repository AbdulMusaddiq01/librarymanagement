using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class FinePayments
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Member")]
        public int? MemberId { get; set; }
        public Members? Member { get; set; }

        [NotMapped]
        public decimal? TotalFine {  get; set; }
        [NotMapped]
        public decimal? TotalPaid { get; set; }

        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime? PaidDate { get; set; }

        [Display(Name = "Paid Amount")]
        public decimal PaidAmount { get; set; }
    }
}
