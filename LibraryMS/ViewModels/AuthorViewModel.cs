namespace LibraryMS.ViewModels
{
    public class AuthorViewModel
    {
        public IEnumerable<Author>? authors { get; set; }
        public int currentPage { get; set; }
        public double totalPages { get; set; }
        public string? query { get; set; }
    }
}
