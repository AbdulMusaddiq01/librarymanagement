using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Members
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Member Name")]
        public string Name { get; set; }

        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Membership Date")]
        [DataType(DataType.Date)]
        public DateTime? MembershipDate { get; set; }
    }
}
