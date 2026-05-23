using LSC.OnlineCourse.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.OnlineCourse.Data
{
    public interface ICourseCategoryRepository
    {
        Task<CourseCategory?> GetByIdAsync(int id);
        Task<List<CourseCategory>> GetCourseCategoriesAsync();
    }
}
