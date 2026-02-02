using Api_withpart.DTO;
using Api_withpart.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_withpart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService service;

        public AccountController(IAuthService service)
        {
            this.service = service;
        }

        [HttpPost("register")]

        public async Task<IActionResult> Register(Register_dto userfromreq)
        {
            if (ModelState.IsValid)
            {

                return Ok(await service.Register(userfromreq));
                
            }

            return BadRequest(new {message="Something wrong"});
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Login_dto userfromreq)
        {
            if (ModelState.IsValid)
            {

                return Ok(await service.Login(userfromreq));

            }

            return BadRequest(new { message = "Something wrong" });
        }

    }
}
