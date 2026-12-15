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
        private readonly IFileHandler _fileHandler;
        public BookController(IRepository<Book> bookRepo, IRepository<Author> authorRepo, IRepository<Publisher> publisherRepo, IRepository<Category> categoryRepo , IFileHandler fileHandler)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
            _publisherRepo = publisherRepo;
            _categoryRepo = categoryRepo;
            _fileHandler = fileHandler;
        }
        public async Task<IActionResult> Index(int page = 1, string? query = null)
        {
            var books = await _bookRepo.GetAllAsync(filter: null, cancellationToken: default, Tracked: false, includes: b => b.Include(b => b.Author).Include(b => b.Publisher).Include(b => b.Category));

            var filter = query?.ToLower().Trim();
            if (!string.IsNullOrEmpty(filter))
            {
                books = await _bookRepo.GetAllAsync(b => b.Title.Contains(filter) || b.ISBN.Contains(filter) || b.Author.Name.Contains(filter), cancellationToken: default, Tracked: false);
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

 

            var coverImage = model.CoverImageFile is not null ? await _fileHandler.CreateFileAsync(model.CoverImageFile) : string.Empty;
            var book = new Book
            {
                Title = model.Title,
                ISBN = model.ISBN,
                Description = model.Description,
                Price = model.Price,
                Quantity = model.Quantity,
                PublishedDate = model.PublishedDate,
                AuthorId = model.AuthorId,
                PublisherId = model.PublisherId,
                CategoryId = model.CategoryId,
                CoverImage = coverImage
            };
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
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                Description = book.Description,
                Price = book.Price,
                Quantity = book.Quantity,
                PublishedDate = book.PublishedDate,
                AuthorId = book.AuthorId,
                PublisherId = book.PublisherId,
                CategoryId = book.CategoryId,
                ExistingCoverImage = book.CoverImage,
                authors = authors,
                publishers = publishers,
                categories = categories
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id  , UpdateBookViewModel model)
        {
            var existingBook = await _bookRepo.GetOneAsync(b => b.Id == id, cancellationToken: default, Tracked: false);
            if (existingBook == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                var authors = await _authorRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                var publishers = await _publisherRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                var categories = await _categoryRepo.GetAllAsync(cancellationToken: default, Tracked: false);
                model.authors = authors;
                model.publishers = publishers;
                model.categories = categories;
                model.ExistingCoverImage = existingBook.CoverImage;
                return View(model);
            }

            var coverImage = model.CoverImageFile is not null ? await _fileHandler.CreateFileAsync(model.CoverImageFile) : existingBook.CoverImage;
            var book = new Book
            {
                Id = id,   //to ensure the existing book is updated rather than creating a new one
                Title = model.Title,
                ISBN = model.ISBN,
                Description = model.Description,
                Price = model.Price,
                Quantity = model.Quantity,
                PublishedDate = model.PublishedDate,
                AuthorId = model.AuthorId,
                PublisherId = model.PublisherId,
                CategoryId = model.CategoryId,
                CoverImage = coverImage
            };
            _bookRepo.Update(book);
            await _bookRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Warning"] = "Book updated successfully.";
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
            TempData["Error"] = "Book deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookRepo.GetOneAsync(b => b.Id == id, cancellationToken: default, Tracked: false, includes: b => b.Include(b => b.Author).Include(b => b.Publisher).Include(b => b.Category));
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

    }
}
