using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Commerce_PL.area.Admin.Controller
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService UserService;

        public UserController(IUserService UserService, UserManager<ApplicationUser> userManager)
        {
            this.UserService = UserService;
            UserManager = userManager;
        }

        public UserManager<ApplicationUser> UserManager { get; set; }

        [HttpGet("Users")]
        public async Task< IActionResult> GetUesrs()
        {
            var users = await UserService.GetUsers();
            return Ok(users);

        }
        [AllowAnonymous]

        [HttpGet("UserById/{id}")]
        public IActionResult GetUser([FromRoute] string id)
        {


            var users = UserService.GetUserById(id
                );
            return Ok(users);

        }


        [HttpPatch("block/{Id}")]
        public async Task<IActionResult> BlockUser(string UserId, int days)
        {
            var user = await UserService.Blockuser(UserId, days);
            return Ok(user);
        }
        [HttpPatch("Unblock/{Id}")]
        public async Task<IActionResult> UnBlockUser(string UserId)
        {
            var user = await UserService.UnBlockuser(UserId);
            return Ok(user);
        }
        [HttpGet("Isblocked")]
        public async Task<IActionResult> IsBlocked(string UserId)
        {
            var user = await UserService.IsBlocked(UserId);
            return Ok(user);
        }

        [HttpPatch("ChangeRole")]
        public async Task<IActionResult> ChangeRole(string UserId,string UserRole)
        {
            var user = await UserService.ChangeRole(UserId,UserRole);
            return Ok(new { message = "Role Changed"});
        }



       
    }
}
