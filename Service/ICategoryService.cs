using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public interface ICategoryService
    {
        public Task<List<Category>> GetAsync();
    }
}
