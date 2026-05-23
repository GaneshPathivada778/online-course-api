using LSC.OnlineCourse.Core.Models;
using LSC.OnlineCourse.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.OnlineCourse.Service
{
    public interface ICourseService
    {
        Task<CourseDetailModel> GetCourseByIdAsync(int id);
        Task<List<CourseModel>> GetCoursesAsync(int? categoryId = null);
    }


    public class CourseService : ICourseService
    {
        private readonly ICourseRepository courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            this.courseRepository = courseRepository;
        }
        public async Task<CourseDetailModel> GetCourseByIdAsync(int id)
        {
            var course = await courseRepository.GetCourseByIdAsync(id);
            return course;
        }

        public async Task<List<CourseModel>> GetCoursesAsync(int? categoryId = null)
        {
            var courses = await courseRepository.GetCoursesAsync(categoryId);
            return courses;
        }
    }
}
