using Daily_Expenses.DTOs.Expense;
using Daily_Expenses.Interfaces;
using Daily_Expenses.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Daily_Expenses.Controllers
{
    [Route("ExpenseApi/[controller]/[action]")]
    [ApiController]
    public class ExpenseController(IExpenseRepositories _expenseRepo) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] bool? room, [FromQuery] int? userid,
          [FromQuery] DateOnly? fromDate, [FromQuery] DateOnly? toDate, [FromQuery] int pageSize = 5, [FromQuery] int pageNumber = 1)
        {
            var expenses = await _expenseRepo.GetAllAsync(room, userid, fromDate, toDate, pageSize, pageNumber);
            return Ok(expenses);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ExpenseCreateUpdateDto expense)
        {
            var exp = new Expense
            {
                Title = expense.Title,
                Amount = expense.Amount,
                Date= expense.Date,
                UserId = expense.UserId,
                Room = expense.Room,

            };
            await _expenseRepo.AddAsync(exp);
            await _expenseRepo.SaveAsync();
            return Ok(exp);
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard(bool? room, int? userid)
        {
            var result = await _expenseRepo.GetDashboardAsync(room,userid);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentExpenses(
    int take = 5,
    bool? room = null,
    int? userId = null)
        {
            var result = await _expenseRepo
                .GetRecentExpensesAsync(take, room, userId);

            return Ok(result);
        }
    }
}
