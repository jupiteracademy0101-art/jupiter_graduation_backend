using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace jupiterGraduation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public IActionResult GetUser()
        {
            return Ok("You are authorized");
        }

    }
}