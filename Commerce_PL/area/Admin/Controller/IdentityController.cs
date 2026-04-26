using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Commerce_PL.area.Admin.Controller
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    public class IdentityController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        public IdentityController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        [HttpPost("Register")]
        public async Task <ActionResult<RegisterResponse>> Register (RegisterRequest register)
        {
            return Ok(await _authenticationService.RegisterAsync(register));
        }

        [HttpPost("Login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest login)
        {
            return Ok(await _authenticationService.LoginAsync(login));
        }
    }
}
