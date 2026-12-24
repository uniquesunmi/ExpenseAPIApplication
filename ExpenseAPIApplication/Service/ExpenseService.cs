using ExpenseAPIApplication.Model;
using ExpenseAPIApplication.Service.Contract;
using ExpenseAPIApplication.Utilities.Dto;

namespace ExpenseAPIApplication.Service;

public class ExpenseService : IExpenseService
{
    public Task<string> AddExpense(AddExpenseDto expenseDto)
    {
        var expense = new Expense
        {
            ExpenseId = Guid.NewGuid()

        };

    public Task<bool> DeleteExpense(Guid expenseId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetExpenseDto>> GetAllexpenses()
    {
        throw new NotImplementedException();
    }

    public Task<GetExpenseDto?> GetExpenseById(Guid expenseId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateExpense(Guid expenseId, UpdateExpenseDto expense)
    {
        throw new NotImplementedException();
    }
}
