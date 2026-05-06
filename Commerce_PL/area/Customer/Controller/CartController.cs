using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Commerce_PL.area.Customer.Controller
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public UserManager<ApplicationUser> _UserManager;

        public CartController(ICartService cartService,UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _UserManager = userManager;
        }


        [HttpPost("addproductcart")]
        public IActionResult AddtoCart([FromForm]CartRequest cart)
        {
        var user= User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result= _cartService.AddtoCart(cart, user);
            return result ? Ok() : BadRequest();
        }
        [HttpGet]
        public IActionResult getUserCart(string UserId)
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = _cartService.CartSummaryResponse(UserId);
            return Ok(result);
        }
    }
}
