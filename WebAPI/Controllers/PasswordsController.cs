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

        //Where is the action that calls the password service and returns the score? The client calls POST /api/Passwords, and this controller has no action yet
        public PasswordsController(IStrongPassword strongPassword)
        {
            _strongPassword = strongPassword;
        }
    }
}
