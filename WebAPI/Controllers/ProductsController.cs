using Microsoft.AspNetCore.Mvc;
using Service;
using Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        IProductService _productService;
        //Who gives the controller an IProductService? The assignment asks to register it in Program.cs (AddScoped)
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

    
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get(string? name, string? desc, int?[] categoriesId, int? minPrice, int? maxPrice, int position, int skip)
        {
            IEnumerable<Product> products = await _productService.GetAsync(name, desc, categoriesId, minPrice, maxPrice, position, skip);
            if (products != null)
                return Ok(products);
            return NotFound();
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product?>> Get(int id)
        {
            Product? product = await _productService.GetByIdAsync(id);
            if (product != null)
                return Ok(product);
            return NotFound();
        }
    }
}
