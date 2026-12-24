using ExpenseAPIApplication.Model;
using ExpenseAPIApplication.Service.Contract;
using ExpenseAPIApplication.Utilities.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseAPIApplication.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;
    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }



    [HttpPost("AddCategory")]
    public async Task<IActionResult> AddCatogory(AddCategoryDto addCatogory)
    {
        return Ok(await _service.AddCategory(addCatogory));
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetCategoryBYid()
    {
        var category = await _service.GetAllCategories();

        if (category == null)
        {
            return NotFound("Category not found.");
        }

        return Ok(category);
    }

    [HttpPut("UpdateCategory")]
    public async Task<IActionResult> EditCategory(Guid id, UpdateCategoryDto updateCategory)
    {
        return Ok(await _service.UpdateCategory(id, updateCategory));
    }

    [HttpDelete("DeleteCategory/{id:guid}")]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        var result = await _service.DeleteCategory(id);

        if (!result)
        {
            return NotFound("Category not found.");
        }

        return Ok("Category deleted successfully.");
    }
}

