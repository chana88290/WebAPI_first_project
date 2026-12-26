using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Entities;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        StoreDBContext _dbContext;
        public ProductRepository(StoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Product>> GetAsync(string? name, string? desc, int?[] categoriesId, int? minPrice, int? maxPrice, int position, int skip)
        {
            var query = _dbContext.Products.Include(product => product.Category)
                        .Where(product =>
                        (name == null || product.ProductName.Contains(name))
                        && (desc == null || product.Description.Contains(desc))
                        && (categoriesId.Length == 0 || categoriesId.Contains(product.CategoryId))
                        && (minPrice == null || product.Price >= minPrice)
                        && (maxPrice == null || product.Price <= maxPrice))
                        .OrderBy(product => product.Price);

            // Without paging values (0) all products are returned.
            IQueryable<Product> pagedQuery = position > 0 && skip > 0
                ? query.Skip((position - 1) * skip).Take(skip)
                : query;

            IEnumerable<Product> products = await pagedQuery.ToListAsync();
            return products;
        }
        public async Task<Product?> GetByIdAsync(int id)
        {
            Product? product = await _dbContext.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
            return product;
        }
    }
}
