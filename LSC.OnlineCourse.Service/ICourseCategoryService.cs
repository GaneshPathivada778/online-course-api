using LSC.OnlineCourse.Core.Models;
using LSC.OnlineCourse.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.OnlineCourse.Service
{
    // this is the place we need to perform the business logic
    public interface ICourseCategoryService
    {
        Task<CourseCategoryModel?> GetByIdAsync(int id);

        Task<List<CourseCategoryModel>> GetCourseCategories();

    }

    public class CourseCategoryService : ICourseCategoryService
    {
        private readonly ICourseCategoryRepository categoryRepository;

        public CourseCategoryService(ICourseCategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }
        public async Task<CourseCategoryModel?> GetByIdAsync(int id)
        {
            var data = await categoryRepository.GetByIdAsync(id);


            return data == null ? null : new CourseCategoryModel()
            {
                CategoryId = data.CategoryId,
                Description = data.Description,
                CategoryName = data.CategoryName
            };
        }

        public async Task<List<CourseCategoryModel>> GetCourseCategories()
        {
            var data = await categoryRepository.GetCourseCategoriesAsync();
            var modelData = data.Select(s => new CourseCategoryModel()
            {
                CategoryId = s.CategoryId,
                CategoryName = s.CategoryName,
                Description = s.Description,
            }).ToList();

            return modelData;
        }
    }
}
