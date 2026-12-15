using LibraryMS.Repoistories;
using LibraryMS.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMS.Areas.Admin.Controllers
{
    [Area(SD.ADMIN_AREA)]
    public class CategoryController : Controller
    {
        private readonly IRepository<Category> _categoryRepo;
        public CategoryController(IRepository<Category> categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public async Task<IActionResult> Index(int page = 1, string? query = null)
        {

            var categories = await _categoryRepo.GetAllAsync( null ,cancellationToken: default,Tracked: false , c =>c.Include(c=>c.Books));

            //search 
            if (!string.IsNullOrEmpty(query)) 
            {
                var filter = query.ToLower().Trim();
                categories = await _categoryRepo.GetAllAsync(c=>c.Name.Contains(filter));
            }
            //Pagination
            int totalItems = categories.Count();
            categories = categories.Skip((page - 1) *10).Take(10);

            double totalPages = Math.Ceiling(totalItems / 10.0);
            var viewModel = new CategoryViewModel
            {
                categories = categories,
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

        //flattened category view model is used to avoid overposting attacks
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateFlattenedCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var category = new Category
            {
                Name = model.Name
            };
            await _categoryRepo.CreateAsync(category);
            await _categoryRepo.CommitChangesAsync(cancellationToken:default);
            TempData["Success"] = "Category created successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepo.GetOneAsync(x=>x.Id == id);
            if(category is null)
            {
                return View();
            }
            _categoryRepo.Delete(category);
            await _categoryRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = " Category deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepo.GetOneAsync(x => x.Id == id);
            if (category is null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Category category)
        {
            
           if(category is null)
            {
                return View(category);
            }
            _categoryRepo.Update(category);
            await _categoryRepo.CommitChangesAsync(cancellationToken: default);
            TempData["Success"] = "Category updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryRepo.GetOneAsync(x => x.Id == id , cancellationToken: default , false , a=>a.Include(b=>b.Books));
            if (category is null)
            {
                return NotFound();
            }
            return View(category);
        }
    }
}
