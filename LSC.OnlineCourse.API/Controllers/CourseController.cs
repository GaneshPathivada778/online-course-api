using LSC.OnlineCourse.Core.Models;
using LSC.OnlineCourse.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LSC.OnlineCourse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService courseService;

        public CourseController(ICourseService courseService)
        {
            this.courseService = courseService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CourseModel>>> GetAllCoursesAsync()
        {
            var courses = await courseService.GetCoursesAsync();
            return Ok(courses);
        }

        [HttpGet("Category/{categoryId}")]
        public async Task<ActionResult<List<CourseModel>>> GetAllCoursesAsync([FromRoute] int categoryId)
        {
            var courses = await courseService.GetCoursesAsync(categoryId);
            return Ok(courses);
        }

        [HttpGet("Detail/{courseId}")]
        public async Task<ActionResult<List<CourseDetailModel>>> GetCourseById([FromRoute] int courseId)
        {
            var course = await courseService.GetCourseByIdAsync(courseId);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }
    }
}
