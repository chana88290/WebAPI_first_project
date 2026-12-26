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
        private readonly IMapper _mapper;

        public UsersController(IUsersService usersService, IMapper mapper)
        {
            _usersService = usersService;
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
            User? newuser = await _usersService.PostAsync(user);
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
        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserResponseDTO>> Put(int id, [FromBody] UserRequestDTO userDTO)
        {
            User user = _mapper.Map<User>(userDTO);
            User? updatedUser = await _usersService.PutAsync(id, user);
            if (updatedUser == null)
                return BadRequest("Password is not strong enough");
            return Ok(_mapper.Map<UserResponseDTO>(updatedUser));
        }
    }
}
