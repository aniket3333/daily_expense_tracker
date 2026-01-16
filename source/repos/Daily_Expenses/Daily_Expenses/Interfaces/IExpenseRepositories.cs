using Daily_Expenses.DTOs.Dashboard;
using Daily_Expenses.DTOs.Expense;
using Daily_Expenses.DTOs.Page;
using Daily_Expenses.Models;

namespace Daily_Expenses.Interfaces
{
    public interface IExpenseRepositories
    {
       Task<PagedResult<ExpenseResponseDto>> GetAllAsync(bool? room, int? userid, DateOnly? fromDate, DateOnly? toDate, int pageSize, int pageNumber);
       Task AddAsync(Expense expense);
       Task<ExpensesDashboardDTO> GetDashboardAsync(bool? room, int? userid);
        Task<List<RecentExpenseDto>> GetRecentExpensesAsync(
   int take = 5,
   bool? room = null,
   int? userId = null);
       Task SaveAsync();
    }
}
