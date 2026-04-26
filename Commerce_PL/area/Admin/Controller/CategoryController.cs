using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Commerce_PL.area.Admin.Controller
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }
        [HttpPost]
        public IActionResult AddCategory([FromForm]CategoryRequest categoryRequest)
        {
            categoryService.Add(categoryRequest);

            return Ok();
        }
    }
}
