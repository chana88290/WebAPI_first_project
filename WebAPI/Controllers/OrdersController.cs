using AutoMapper;
using DTOs;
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
        private readonly IMapper _mapper;
        public OrdersController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponseDTO?>> Get(int id)
        {
            Order? order = await _orderService.GetByIdAsync(id);
            if(order == null)
                return NotFound();
            OrderResponseDTO orderDTO = _mapper.Map<OrderResponseDTO>(order);
            return Ok(orderDTO);
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<OrderResponseDTO>> Post([FromBody] OrderRequestDTO orderDTO)
        {
            Order order = _mapper.Map<Order>(orderDTO);
            Order neworder = await _orderService.PostAsync(order);
            if (neworder == null)
                return BadRequest("The order could not be created");
            OrderResponseDTO neworderDTO = _mapper.Map<OrderResponseDTO>(neworder);
            return CreatedAtAction(nameof(Get), new { id = neworderDTO.Id }, neworderDTO);
        }
    }
}
