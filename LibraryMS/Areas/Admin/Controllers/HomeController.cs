using Microsoft.AspNetCore.Mvc;

namespace LibraryMS.Areas.Admin.Controllers
{
    [Area(SD.ADMIN_AREA)]
    public class HomeController : Controller
    {
        private readonly IRepository<Book> _bookRepo;
        private readonly IRepository<Author> _authorRepo;
        private readonly IRepository<Category> _categoryRepo;
        private readonly IRepository<Publisher> _publisherRepo;

        public HomeController(
            IRepository<Book> bookRepo,
            IRepository<Author> authorRepo,
            IRepository<Category> categoryRepo,
            IRepository<Publisher> publisherRepo)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
            _categoryRepo = categoryRepo;
            _publisherRepo = publisherRepo;
        }

        public async Task<IActionResult> Index()
        {
            var books = (await _bookRepo.GetAllAsync(
                cancellationToken: default,
                Tracked: false,
                includes: b => b.Include(b => b.Author).Include(b => b.Category))).ToList();

            var authors = await _authorRepo.GetAllAsync(cancellationToken: default, Tracked: false);
            var categories = await _categoryRepo.GetAllAsync(cancellationToken: default, Tracked: false);
            var publishers = await _publisherRepo.GetAllAsync(cancellationToken: default, Tracked: false);

            var viewModel = new AdminDashboardViewModel
            {
                TotalBooks = books.Count,
                TotalAuthors = authors.Count(),
                TotalCategories = categories.Count(),
                TotalPublishers = publishers.Count(),
                TotalQuantity = books.Sum(b => b.Quantity),
                OutOfStockBooks = books.Count(b => b.Quantity == 0),
                InventoryValue = books.Sum(b => b.Price * b.Quantity),
                RecentBooks = books.OrderByDescending(b => b.Id).Take(5),
                LowStockBooks = books.Where(b => b.Quantity <= 5)
                                     .OrderBy(b => b.Quantity)
                                     .Take(5)
            };

            return View(viewModel);
        }
    }
}