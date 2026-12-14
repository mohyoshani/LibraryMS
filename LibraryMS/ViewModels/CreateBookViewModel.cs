namespace LibraryMS.ViewModels
{
    public class CreateBookViewModel
    {
        public Book book { get; set; } = new Book();
        public IEnumerable<Author>? authors { get; set; }
        public IEnumerable<Publisher>? publishers { get; set; }
        public IEnumerable<Category>? categories { get; set; }
    }
}
