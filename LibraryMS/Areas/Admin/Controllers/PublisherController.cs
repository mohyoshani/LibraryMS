namespace LibraryMS.Areas.Admin.Controllers
{
    [Area(SD.ADMIN_AREA)]
    public class PublisherController : Controller
    {
        private readonly IRepository<Publisher> _publisherRepo;
        public PublisherController(IRepository<Publisher> publisherRepo)
        {
            _publisherRepo = publisherRepo;
        }
        public async Task<IActionResult> Index(int page = 1, string? query = null)
        {
            var publishers = await _publisherRepo.GetAllAsync(null,cancellationToken: default, Tracked: false, p=>p.Include(p=>p.Books));

            var filter = query?.ToLower().Trim();
            if (!string.IsNullOrEmpty(filter))
            {
                publishers = await _publisherRepo.GetAllAsync(p => p.Name.Contains(filter));
            }
            double totalPages = Math.Ceiling(publishers.Count() / 10.0);
            int totalPublishers = publishers.Count();

            publishers = publishers.Skip((page - 1) * 10).Take(10);

            var viewModel = new PublisherViewModel
            {
                publishers = publishers,
                currentPage = page,
                totalPages = totalPages,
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
        public async Task<IActionResult> Create(Publisher publisher)
        {
            if (!ModelState.IsValid)
            {
                return View(publisher);
            }

            await _publisherRepo.CreateAsync(publisher, cancellationToken: default);
            await _publisherRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = "Publisher created successfully.";
            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var publisher = await _publisherRepo.GetOneAsync(p => p.Id == id, cancellationToken: default);
            if (publisher is null)
            {
                return NotFound();
            }

            return View(publisher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Publisher publisher)
        {
            if (!ModelState.IsValid)
            {
                return View(publisher);
            }
             _publisherRepo.Update(publisher);
            await _publisherRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = "Publisher updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var publisher = await _publisherRepo.GetOneAsync(p => p.Id == id, cancellationToken: default);
            if (publisher is null)
            {
                return View();
            }
            _publisherRepo.Delete(publisher);
            await _publisherRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = "Publisher deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var publisher = await _publisherRepo.GetOneAsync(x => x.Id == id, cancellationToken: default, false, a => a.Include(b => b.Books));
            if (publisher is null)
            {
                return NotFound();
            }
            return View(publisher);
        }
    }
}
