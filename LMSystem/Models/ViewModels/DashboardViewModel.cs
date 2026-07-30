namespace LMSystem.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }
        public int TotalBorrowRecords { get; set; }

        public List<Book> RecentBooks { get; set; } = new();
        public List<BorrowRecord> ActiveBorrows { get; set; } = new();
        public List<BorrowRecord> RecentActivity { get; set; } = new();
    }
}
