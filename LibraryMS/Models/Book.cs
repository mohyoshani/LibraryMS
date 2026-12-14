namespace LibraryMS.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
        public int Quantity { get; set; } = 0;
        public string CoverImage { get; set; } = string.Empty;

        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;
        public int AuthorId { get; set; }
        public int PublisherId { get; set; }
        public int CategoryId { get; set; }

        public Author? Author { get; set; }
        public Publisher? Publisher { get; set; }
        public Category? Category { get; set; }

    }
}
