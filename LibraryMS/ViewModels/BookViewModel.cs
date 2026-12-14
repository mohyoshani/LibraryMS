namespace LibraryMS.ViewModels
{
    public class BookViewModel
    {
        public int currentPage { get; set; }
        public double totalPages { get; set; }
        public IEnumerable<Book>? books { get; set; }
        public string? query { get; set; }
    }
}
