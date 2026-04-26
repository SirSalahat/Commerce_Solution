using Commerce_BLL.Services.Classes;
using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Commerce_PL.Area.Admin.Controller
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    [Authorize(Roles ="Admin")]

    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
           _productService = productService;
        }
        [HttpPost("Add")]
        public IActionResult AddProduct([FromBody]ProductRequest productRequest)
        {
            var result= _productService.Add(productRequest);
            return Ok();
        }
    }
}
