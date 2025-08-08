using Microsoft.AspNetCore.Mvc;

namespace CustomAuth.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ActionController : ControllerBase
    {
        public ActionResult testAuth() {
        
        
             return Ok();
        
        
        }
    }
}
