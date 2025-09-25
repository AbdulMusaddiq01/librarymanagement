namespace LibraryManagement.Models
{
    public class Dashboard
    {
        public int TotalMembers { get; set; }
        public int? TotalBooks { get; set;}
        public int? BorrowedBooks { get; set;}
        public int? OverDueBooks { get; set;}
        public decimal? TotalFine { get; set;}
        public decimal? PaidFine { get; set; }
        public decimal? DueFine { get; set; }
    }
}
