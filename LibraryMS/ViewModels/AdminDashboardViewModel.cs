namespace LibraryMS.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalAuthors { get; set; }
        public int TotalCategories { get; set; }
        public int TotalPublishers { get; set; }
        public int TotalQuantity { get; set; }
        public int OutOfStockBooks { get; set; }
        public decimal InventoryValue { get; set; }

        public IEnumerable<Book> RecentBooks { get; set; } = [];
        public IEnumerable<Book> LowStockBooks { get; set; } = [];
    }
}
