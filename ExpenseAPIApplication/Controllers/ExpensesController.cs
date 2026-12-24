using ExpenseAPIApplication.Service.Contract;
using ExpenseAPIApplication.Utilities.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseAPIApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _service;

        public ExpensesController(IExpenseService service )
        {
            _service = service;
        }


        [HttpPost("AddExpense")]
        public async Task<IActionResult>AddExpense(AddExpenseDto addExpense)
        {
            return Ok(await _service.AddExpense(addExpense));
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllExpenses()
        {
            return Ok(await _service.GetAllexpenses());
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetExpenseById(int id)
        {
            return Ok(await _service.GetExpenseById(id));
        }

        [HttpPut("UpdateExpense/{id}")]
        public async Task<IActionResult> UpdateExpense(int id, UpdateExpenseDto updateExpense)
        {
            return Ok(await _service.UpdateExpense(id, updateExpense));
        }

   
        [HttpDelete("DeleteExpense/{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            return Ok(await _service.DeleteExpense(id));


        }
}


