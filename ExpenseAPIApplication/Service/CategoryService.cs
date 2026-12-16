using ExpenseAPIApplication.Data;
using Microsoft.EntityFrameworkCore;
using ExpenseAPIApplication.Model;
using ExpenseAPIApplication.Service.Contract;
using ExpenseAPIApplication.Utilities.Dto;

namespace ExpenseAPIApplication.Service;

public class CategoryService : ICategoryService

{
    private readonly ApplicationDbContext _context;
    private object await_context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;

    }
   public async Task<string> AddCategory(AddCategoryDto CategoryDto)
    {
        var category = new Category 
        {
            Id = Guid.NewGuid(),
            Name =CategoryDto .Name,
            CategoryType =CategoryDto.CategoryType,
            CreatedOn = DateTime.Now,
        };

        await _context.Categories.AddAsync(category);
        var result = await _context.SaveChangesAsync();

        if (result <= 0)
        {
            return "Failed to add category.";
        }
        return category.Id.ToString();



    }

    public async Task<bool> DeleteCategory(Guid categoryId)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category == null)
        {
            return false;
        }

        _context.Categories.Remove(category);

        var result = await _context.SaveChangesAsync();

        return result > 0;
    }





    public async Task<IEnumerable<GetCategoryDto>> GetAllCategories()
    {
       var categories =await _context.Categories
            FirstorDefaultAsync(=> c.Id == categories);

    }

    public Task<bool> UpdateCategory(Guid categoryId, UpdateCategoryDto category)
    {
        throw new NotImplementedException();
    }
}
