using Microsoft.AspNetCore.Mvc;
using Services;
using Zxcvbn;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StrongPasswordController : ControllerBase
    {
        private readonly IStrongPasswordService _strongPasswordService;
        public StrongPasswordController(IStrongPasswordService strongPasswordService)
        {
            _strongPasswordService = strongPasswordService;
        }
        // POST api/<StrongPasswordController>
        //The assignment asks controller actions to use DTOs (for example a PasswordScoreDto), not the plain model Result
        [HttpPost]
        public ActionResult<Result> Post([FromBody] string password)
        {    
            return Ok(_strongPasswordService.GetStrongPassword(password));
        }
    }
}
