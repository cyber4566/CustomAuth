using Microsoft.AspNetCore.Mvc;

namespace CustomAuth.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActionController : ControllerBase
    {
        [Route("TEST")]
        [HttpGet]
        public ActionResult testAuth() {
        
        
             return Ok();
        
        
        }
    }
}
