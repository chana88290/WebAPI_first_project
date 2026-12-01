using System;
using System.Collections.Generic;
using System.Text;
using Entities;

namespace Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAsync(string? name, string? desc, int?[] categoriesId, int? minPrice, int? maxPrice, int position, int skip);
        Task<Product?> GetByIdAsync(int id);
    }
}
