using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Service;
using Entities;
using Microsoft.Extensions.Configuration;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly IStrongPassword _strongPassword;
        private readonly IConfiguration _configuration;

        public UsersController(IUsersService usersService, IStrongPassword strongPassword, IConfiguration configuration)
        {
            _usersService = usersService;
            _strongPassword = strongPassword;
            _configuration = configuration;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User?>> Get(int id)
        {
            User? user = await _usersService.GetByIdAsync(id);
            if (user != null)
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
            int score = _configuration.GetValue<int>("StrongPasswordScore:User");
            if (_strongPassword.GetStrongPassword(user.Password) < score)
            {
                return BadRequest("Password is not strong enough");
            }
            await _usersService.PutAsync(id, user);
            return Ok();
        }
    }
}
