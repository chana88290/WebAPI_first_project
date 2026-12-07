using Microsoft.AspNetCore.Mvc;
using Service;
using Zxcvbn;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordsController : ControllerBase
    {
        private readonly IStrongPassword _strongPassword;

        public PasswordsController(IStrongPassword strongPassword)
        {
            _strongPassword = strongPassword;
        }

        // POST api/<PasswordsController>
        [HttpPost]
        public IActionResult Post([FromBody] string password)
        {
            return Ok(_strongPassword.GetStrongPassword(password));
        }
    }
}
