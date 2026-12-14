namespace LibraryMS.ViewModels
{
    public class UpdateBookViewModel
    {
        public Book book { get; set; } = null!;
        public IEnumerable<Author>? authors { get; set; }
        public IEnumerable<Publisher>? publishers { get; set; }
        public IEnumerable<Category>? categories { get; set; }
    }
}
