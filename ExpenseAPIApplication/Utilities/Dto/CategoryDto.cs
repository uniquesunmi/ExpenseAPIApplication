using ExpenseAPIApplication.Model;
using System.Threading.Tasks.Dataflow;

namespace ExpenseAPIApplication.Utilities.Dto;

public record AddCategoryDto(string Name, CategoryType CategoryType, DateTime CreatedOn, bool IsDeleted);

public class GetCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CategoryType CategoryType { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedOn { get; set; } 
    public bool IsDeleted { get; set; }
    public List<Expenses> Expenses { get; set; } = new List<Expenses>();
}
public class UpdateCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public CategoryType CategoryType { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedOn { get; set; }
    public bool IsDeleted { get; set; }
}
 