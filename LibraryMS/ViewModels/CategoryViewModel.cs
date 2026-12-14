namespace LibraryMS.ViewModels
{
    public class CategoryViewModel
    {
        public double totalPages { get; set; }
        public int currentPage { get; set; }
        public IEnumerable<Category>? categories { get; set; }
        public string? query { get; set; } 
    }
}
