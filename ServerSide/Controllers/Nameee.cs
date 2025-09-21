using Microsoft.AspNetCore.Mvc;
using ServerSide.Services;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Nameee : Controller
    {
      
        [HttpGet("name")]
     
        public ActionResult<string> GetHi()
        {
            return Ok("Anislag/Kim");
        }
    }
}
