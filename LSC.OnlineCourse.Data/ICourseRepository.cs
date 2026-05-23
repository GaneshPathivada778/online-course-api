using LSC.OnlineCourse.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.OnlineCourse.Data
{
    public interface ICourseRepository
    {

        Task<CourseDetailModel> GetCourseByIdAsync(int id);
        Task<List<CourseModel>> GetCoursesAsync(int? categoryId = null);
    }
}
