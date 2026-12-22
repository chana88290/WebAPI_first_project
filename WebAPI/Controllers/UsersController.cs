using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Service;
using Entities;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using DTOs;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly IStrongPassword _strongPassword;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public UsersController(IUsersService usersService, IStrongPassword strongPassword, IConfiguration configuration, IMapper mapper)
        {
            _usersService = usersService;
            _strongPassword = strongPassword;
            _configuration = configuration;
            _mapper = mapper;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDTO?>> Get(int id)
        {
            User? user = await _usersService.GetByIdAsync(id);
            if (user == null)
                return NotFound();
            UserResponseDTO userDTO = _mapper.Map<UserResponseDTO>(user);
            return Ok(userDTO);
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<UserResponseDTO?>> Post([FromBody] UserRequestDTO userDTO)
        {
            User user = _mapper.Map<User>(userDTO);
            User newuser = await _usersService.PostAsync(user);
            if (newuser == null)
                return BadRequest("Password is not strong enough");
            UserResponseDTO newuserDTO = _mapper.Map<UserResponseDTO>(newuser);
            return CreatedAtAction(nameof(Get), new { id = newuserDTO.Id }, newuserDTO);
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserResponseDTO?>> Post([FromBody] UserLoginDTO userloginDTO)
        {
            Userlog user = _mapper.Map<Userlog>(userloginDTO);
            User? newuser = await _usersService.PostLoginAsync(user);
            if (newuser == null)
                return NotFound();
            UserResponseDTO newuserDTO = _mapper.Map<UserResponseDTO>(newuser);
            return Ok(newuserDTO);
        }


        // PUT api/<UsersController>/5
        //The assignment asks controller actions to use DTOs (for example UserDto), not the entity User
        [HttpPut("{id}")]
        public async Task<ActionResult<User?>> Put(int id, [FromBody] UserRequestDTO userDTO)
        {
            User? user = _mapper.Map<User>(userDTO);
            int score = int.Parse(_configuration["StrongPasswordScore:User"]);
            if (_strongPassword.GetStrongPassword(user.Password) < score)
            {
                return BadRequest("Password is not strong enough");
            }
            await _usersService.PutAsync(id, user);
            return Ok();
        }
    }
}
