namespace LibraryMS.ViewModels
{
    public class UpdateBookViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;

        public int AuthorId { get; set; }
        public int PublisherId { get; set; }
        public int CategoryId { get; set; }

        public IFormFile? CoverImageFile { get; set; }
        public string? ExistingCoverImage { get; set; } 
        public IEnumerable<Author>? authors { get; set; }
        public IEnumerable<Publisher>? publishers { get; set; }
        public IEnumerable<Category>? categories { get; set; }
    }
}
