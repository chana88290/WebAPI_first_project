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
        //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
        public async Task<IEnumerable<Product>> GetAsync(string? name, string? desc, int?[] categoriesId, int? minPrice, int? maxPrice, int position, int skip)
        {
            var query = _dbContext.Products.Include(product => product.Category).Where(product =>
            (name == null || product.ProductName.Contains(name))
            && (desc == null || product.Description.Contains(desc))
            && (categoriesId.Length == 0 || categoriesId.Contains(product.CategoryId))
            && (minPrice == null || product.Price >= minPrice)
            && (maxPrice == null || product.Price <= maxPrice))
            .OrderBy(product => product.Price);

            IEnumerable<Product> products = await query.ToListAsync();
            return products;
        }
        public async Task<Product?> GetByIdAsync(int id)
        {
            //The assignment asks all functions to use async/await: use FirstOrDefaultAsync() and await it instead of the synchronous FirstOrDefault()
            Product product = _dbContext.Products.Include(product => product.Category).Where(p => p.Id == id).FirstOrDefault();
            return product;
        }
    }
}
