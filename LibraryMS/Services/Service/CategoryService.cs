

//using LibraryMS.Repoistories;
//using LibraryMS.ViewModels;

//namespace LibraryMS.Services.Service
//{
//    public class CategoryService : ICategory
//    {
//        private readonly IRepository<Category> _categoryRepo;
//        public CategoryService(IRepository<Category> categoryRepo)
//        {
//            _categoryRepo = categoryRepo;
//        }
//        public async Task CreateCategory(CreateCategoryViewModel vm, CancellationToken cancellationToken)
//        {
//            //throw new NotImplementedException();
//            if(vm is null)
//            {
//                vm.category = new Category();
//            }

//             await _categoryRepo.CreateAsync(vm.category, cancellationToken);
//            await _categoryRepo.CommitChangesAsync(cancellationToken);
//        }

//        public Task<bool> DeleteCategory(int id, CancellationToken cancellationToken)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<CategoryViewModel> GetAllCategories(int pageNumber, int pageSize, string query, CancellationToken cancellationToken)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<Category> SingleCategory(int id, CancellationToken cancellationToken)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<bool> UpdateCategory(int id, CreateCategoryViewModel category, CancellationToken cancellationToken)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
