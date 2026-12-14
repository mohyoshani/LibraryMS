using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMS.Areas.Admin.Controllers
{
    [Area(SD.ADMIN_AREA)]
    public class BookController : Controller
    {
        private readonly IRepository<Book> _bookRepo;
        private readonly IRepository<Author> _authorRepo;
        private readonly IRepository<Publisher> _publisherRepo;
        private readonly IRepository<Category> _categoryRepo;
        public BookController(IRepository<Book> bookRepo, IRepository<Author> authorRepo, IRepository<Publisher> publisherRepo, IRepository<Category> categoryRepo)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
            _publisherRepo = publisherRepo;
            _categoryRepo = categoryRepo;
        }
        public async Task<IActionResult> Index(int page = 1, string? query = null)
        {
            var books = await _bookRepo.GetAllAsync(filter: null, cancellationToken: default, Tracked: false, includes: b => b.Include(b => b.Author).Include(b => b.Publisher).Include(b => b.Category));

            var filter = query?.ToLower().Trim();
            if (!string.IsNullOrEmpty(filter))
            {
                books = await _bookRepo.GetAllAsync(b => b.Title.Contains(filter) || b.ISBN.Contains(filter), cancellationToken: default, Tracked: false);
            }

            //Pagination
            int totalBooks = books.Count();
            double totalPages = Math.Ceiling(totalBooks / 10.0);
            books = books.Skip((page - 1) * 10).Take(10);

            var viewModel = new BookViewModel
            {
                books = books,
                currentPage = page,
                totalPages = totalPages,
                query = query
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var authors = await _authorRepo.GetAllAsync(cancellationToken: default, Tracked: false);
            var publishers = await _publisherRepo.GetAllAsync(cancellationToken: default, Tracked: false);
            var categories = await _categoryRepo.GetAllAsync(cancellationToken: default, Tracked: false);

            var viewModel = new CreateBookViewModel
            {
                book = new Book(),
                authors = authors,
                publishers = publishers,
                categories = categories
            };

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(CreateBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var authors = await _authorRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                var publishers = await _publisherRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                var categories = await _categoryRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                model.authors = authors;
                model.publishers = publishers;
                model.categories = categories;
                return View(model);
            }
            var book = model.Adapt<Book>();
            await _bookRepo.CreateAsync(book, cancellationToken: default);

            //without mapster

            //await _bookRepo.CreateAsync(model.book, cancellationToken: default);

            await _bookRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = "Book created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]

        public async Task<IActionResult> Update(int id)
        {
            var book = await _bookRepo.GetOneAsync(b=>b.Id == id, cancellationToken: default, Tracked: false);
            if (book == null)
            {
                return NotFound();
            }

            var authors = await _authorRepo.GetAllAsync(cancellationToken: default, Tracked: false);
            var publishers = await _publisherRepo.GetAllAsync(cancellationToken: default, Tracked: false);
            var categories = await _categoryRepo.GetAllAsync(cancellationToken: default, Tracked: false);

            var viewModel = new UpdateBookViewModel
            {
                book = book,
                authors = authors,
                publishers = publishers,
                categories = categories
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Update(UpdateBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var authors = await _authorRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                var publishers = await _publisherRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                var categories = await _categoryRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                model.authors = authors;
                model.publishers = publishers;
                model.categories = categories;
                return View(model);
            }
            var book = model.Adapt<Book>();
            _bookRepo.Update(book);
            await _bookRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = "Book updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookRepo.GetOneAsync(b => b.Id == id, cancellationToken: default);
            if (book == null)
            {
                return NotFound();
            }
            _bookRepo.Delete(book);
            await _bookRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = "Book deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
