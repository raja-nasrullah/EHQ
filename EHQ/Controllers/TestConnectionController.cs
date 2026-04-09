using Microsoft.AspNetCore.Mvc;

namespace EHQ.Controllers
{
    [ApiController] // 👈 This tells .NET this is for an API (React), not a View
    [Route("api/[controller]")] // URL: https://localhost:7075/api/testconnection
    public class TestConnectionController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                status = "Connected",
                message = "React and .NET are talking!",
                time = DateTime.Now
            });
        }
    }
}