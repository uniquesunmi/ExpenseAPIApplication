using ExpenseAPIApplication.Utilities.Dto;

namespace ExpenseAPIApplication.Service.Contract;

public interface IExpenseService
{

        Task<string> AddExpense(AddExpenseDto expenseDto);
        Task<IEnumerable<GetExpenseDto>> GetAllexpenses();
       Task<GetExpenseDto?> GetExpenseById(Guid expenseId);
    Task<bool> UpdateExpense(Guid expenseId, UpdateExpenseDto expense);
        Task<bool> DeleteExpense(Guid expenseId);
 }



