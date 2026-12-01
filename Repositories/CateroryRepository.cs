using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        StoreDBContext _dBContext;

        public CategoryRepository(StoreDBContext dbContext)
        {
            _dBContext = dbContext;
        }
        public async Task<List<Category>> GetAsync()
        {
            return await _dBContext.Categories.ToListAsync();
        }
    }
}
