using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order?>> Get(int id)
        {
            Order? order = await _orderService.GetByIdAsync(id);
            if(order != null)
                return Ok(order);
            return NotFound();
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] Order order)
        {
            Order neworder = await _orderService.PostAsync(order);
            if (neworder == null)
                return BadRequest("The order could not be created");
            return CreatedAtAction(nameof(Get), new { id = neworder.Id }, neworder);
        }
    }
}
