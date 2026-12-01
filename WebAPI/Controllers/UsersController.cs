using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Service;
using Entities;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly IStrongPassword _strongPassword;

        public UsersController(IUsersService usersService, IStrongPassword strongPassword)
        {
            _usersService = usersService;
            _strongPassword = strongPassword;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User?>> Get(int id)
        {
            User? user = await _usersService.GetByIdAsync(id);
            if(user != null)
                return Ok(user);
            return NotFound();
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<User?>> Post([FromBody] User user)
        {
            User newuser = await _usersService.PostAsync(user);
            if (newuser == null)
                return BadRequest("Password is not strong enough");
            return CreatedAtAction(nameof(Get), new { id = newuser.Id }, newuser);
        }

        [HttpPost("login")]
        public async Task<ActionResult<User?>> Post([FromBody] Userlog user)
        {
            var user_1 =await _usersService.PostLoginAsync(user);
            if (user == null)
                return NotFound();
            return Ok(user_1);
        }


        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<User?>> Put(int id, [FromBody] User user)
        {
            if (_strongPassword.GetStrongPassword(user.Password) < 3)
            {
                return BadRequest("Password too weak");
            }
            await _usersService.PutAsync(id, user);
            return Ok();
        }
    }
}
