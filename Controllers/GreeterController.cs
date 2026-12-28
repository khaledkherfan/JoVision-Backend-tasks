using Microsoft.AspNetCore.Mvc;

namespace JoVisionBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GreeterController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetGreeting([FromQuery] string? name)
        {
            string greeting = GenerateGreeting(name);

            return Content(greeting);
        }

        private string GenerateGreeting(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "anonymous";
            }

            return $"Hello {name}";
        }
    }
}