namespace LibraryMS.ViewModels
{
    public class PublisherViewModel
    {
        public int currentPage { get; set; }
        public double totalPages { get; set; }
        public IEnumerable<Publisher>? publishers { get; set; }
        public string? query { get; set; }

    }
}
