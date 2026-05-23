using LSC.OnlineCourse.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LSC.OnlineCourse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class CourseCategoryController : ControllerBase
    {
        private readonly ICourseCategoryService courseCategoryService;

        public CourseCategoryController(ICourseCategoryService courseCategoryService)
        {
            this.courseCategoryService = courseCategoryService;
        }

        [HttpGet("id")]
        public async Task<IActionResult> Get(int id)
        {

            var category = courseCategoryService.GetByIdAsync(id);
            return category == null ? NotFound() : Ok(category);
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await courseCategoryService.GetCourseCategories();

            return Ok(categories);
        }


    }
}
