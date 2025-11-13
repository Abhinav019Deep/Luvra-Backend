using Luvra.IServices;
using Luvra.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Luvra.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignUpController : ControllerBase
    {
        private readonly ISignUp _signUpService;
        public SignUpController(ISignUp signUpService)
        {
            _signUpService = signUpService;
        }
        [HttpPut("otp")]
        public IActionResult SignUp([FromBody] SignUpDetails signUp) {

            if (signUp == null)
            {
                return BadRequest("No user data.");
            }
            
            var response = _signUpService.SendOtpToUser(signUp);


            return Ok("SignUped successfully");
        }
    }
}
