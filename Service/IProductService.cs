using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAsync(string? name, string? desc, int?[] categoriesId, int? minPrice, int? maxPrice, int position, int skip);
        Task<Product?> GetByIdAsync(int id);
    }
}
