using ExpenseAPIApplication.Utilities.Dto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExpenseAPIApplication.Service.Contract
{
    public interface ICategoryService
    {
        Task<string> AddCategory(AddCategoryDto CategoryDto);
        Task<IEnumerable<GetCategoryDto>> GetAllCategories();
        Task<bool> UpdateCategory(Guid categoryId, UpdateCategoryDto category);
        Task<bool> DeleteCategory(Guid categoryId);




    }
}
