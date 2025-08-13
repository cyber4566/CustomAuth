using Cryptography.Orchestration.Interface;
using Microsoft.AspNetCore.Mvc;
using Security.ActionFilter;


namespace CustomAuth.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActionController : ControllerBase
    {

        private ICryptography _cryptography;

        public ActionController(ICryptography cryptography) {
        
              _cryptography = cryptography;
        
        }


        [HttpGet]
        [AuthRole(Role = "Dev" )]
        [Route("TEST")]
        public ActionResult testAuth() {


            return Ok();


        }


        [HttpGet]
        [Route("Encrypt")]
        public ActionResult<string> Encrypt(string plaintext) {

            return _cryptography.Encrypt(plaintext); 
        
        
        
        }

        [HttpGet]
        [Route("Decrypt")]
        public ActionResult<string> Decrypt(string ciphertext) { 
        
                return _cryptography.Decrypt(ciphertext);
               
        } 


    }
}
