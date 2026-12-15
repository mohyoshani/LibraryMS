using LibraryMS.Repoistories;
using LibraryMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace LibraryMS.Areas.Admin.Controllers
{
    [Area(SD.ADMIN_AREA)]
    public class AuthorController : Controller
    {
        private readonly IRepository<Author> _authorRepo;
        public AuthorController(IRepository<Author> authorRepo)
        {
            _authorRepo = authorRepo;
        }
        public async Task<IActionResult> Index(int page = 1, string? query = null)
        {
            var authors = await _authorRepo.GetAllAsync( null, cancellationToken: default, Tracked: false , a => a.Include(a => a.Books));

            //search 

            var filter = query?.ToLower().Trim();
            if (!string.IsNullOrEmpty(filter))
            {
                authors = await _authorRepo.GetAllAsync(a => a.Name.Contains(filter));

            }

            //Pagination
            int totalAuthors = authors.Count();
            double totalpages = Math.Ceiling(totalAuthors / 10.0);

            authors = authors.Skip((page - 1) * 10).Take(10);
            var viewModel = new AuthorViewModel
            {
                authors = authors,
                currentPage = page,
                totalPages = totalpages,
                query = query
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(Author author)
        {
            if(!ModelState.IsValid)
            {
                return View(author);
            }

            await _authorRepo.CreateAsync(author , cancellationToken: default);
            await _authorRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = "Author created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var author  = await _authorRepo.GetOneAsync(a=>a.Id == id , cancellationToken: default);
            if(author is null)
            {
                return View();
            }

            _authorRepo.Delete(author);
            await _authorRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Error"] = "Author deleted successfully.";
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var author = await _authorRepo.GetOneAsync(a => a.Id == id, cancellationToken: default);
            if (author is null)
            {
                return NotFound();
            }
            return View(author);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Author author)
        {
            if (author is null)
            {
                return View(author);
            }
            _authorRepo.Update(author);
            await _authorRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Warning"] = "Author updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var author = await _authorRepo.GetOneAsync(a => a.Id == id, cancellationToken: default, Tracked: false, a => a.Include(a => a.Books));
            if (author is null)
            {
                return NotFound();
            }
            return View(author);
        }
    }
}
