using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Commerce_PL.area.Customer.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly ICheckoutService _checkoutService;

        public PaymentController(ICheckoutService checkoutService)
        {
          _checkoutService = checkoutService;
        }
        [HttpPost("Payment")]
        public IActionResult Pay(CheckoutRequest checkoutRequest)
        {
            var userId=User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var result = _checkoutService.PaymentCheckout(checkoutRequest,userId,Request);
            return Ok(result);
        }
        [HttpGet("Success/{orderid}")]
        [AllowAnonymous]
        public IActionResult success([FromRoute]int orderId) 
        {
       var result= _checkoutService.HandelPaymentSuccessProcess(orderId);
            return Ok(result);
        }
    }
}
