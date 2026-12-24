using ExpenseAPIApplication.Model;

namespace ExpenseAPIApplication.Utilities.Dto;

public record AddExpenseDto
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime Date { get; init; }
    public bool IsDeleted { get; init; }
}

public class GetExpenseDto
{
    public string Title { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public Guid CategoryId { get; set; }

    public Category Category { get; set; } = new Category();
}

public record UpdateExpenseDto(string Title, string Description, decimal Amount, DateTime Date, bool IsDeleted, DateTime UpdateOn, Guid UpdatedBy);