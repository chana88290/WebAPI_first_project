using Microsoft.AspNetCore.Mvc;
using Service;
using Entities;
using AutoMapper;
using DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;
        public ProductsController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

    
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> Get(string? name, string? desc, int?[] categoriesId, int? minPrice, int? maxPrice, int position, int skip)
        {
            IEnumerable<Product> products = await _productService.GetAsync(name, desc, categoriesId, minPrice, maxPrice, position, skip);
            if (products == null)
                return NotFound();
            IEnumerable<ProductDTO> productsDTO = _mapper.Map<IEnumerable<ProductDTO>>(products);
            return Ok(productsDTO);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO?>> Get(int id)
        {
            Product? product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            ProductDTO? productDTO = _mapper.Map<ProductDTO>(product);
            return Ok(productDTO);
        }
    }
}
