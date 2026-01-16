using Daily_Expenses.Data;
using Daily_Expenses.DTOs.Dashboard;
using Daily_Expenses.DTOs.Expense;
using Daily_Expenses.DTOs.Page;
using Daily_Expenses.Interfaces;
using Daily_Expenses.Models;
using Microsoft.EntityFrameworkCore;

namespace Daily_Expenses.Repositories
{
    public class ExpenseRepositories(AppDbContext _context) : IExpenseRepositories
    {
        public async Task<PagedResult<ExpenseResponseDto>> GetAllAsync(bool? room, int? userid, DateOnly? fromDate,DateOnly? toDate, int pageSize, int pageNumber)
        {
            var query = _context.Expenses.Include(e => e.User).AsQueryable();
            

            if (room.HasValue)
                query = query.Where(e => e.Room == room.Value);

            if (userid.HasValue)
                query = query.Where(e => e.UserId == userid.Value);

            if (fromDate.HasValue)
            {
                query = query.Where(e =>
                    DateOnly.FromDateTime(e.Date) >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(e =>
                    DateOnly.FromDateTime(e.Date) <= toDate.Value);
            }


            var filteredCount = await query.CountAsync();
            var totalCount = await _context.Expenses.CountAsync();
            var items = await query
                .OrderByDescending(e => e.Date)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new ExpenseResponseDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Amount = e.Amount,
                    Date = e.Date,
                    UserName = e.User.Name,
                    Room = e.Room
                })
                .ToListAsync();
            return new PagedResult<ExpenseResponseDto>
            {
                Items = items,
                TotalRecords = totalCount,
                FilteredRecords = filteredCount
            };
        }


        public async Task AddAsync(Expense expense)
        {
             await _context.Expenses.AddAsync(expense);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<ExpensesDashboardDTO> GetDashboardAsync(bool? room, int? userid)
        {
            var query = _context.Expenses.AsQueryable();

            if (room.HasValue)
                query = query.Where(e => e.Room == room.Value);

            if (userid.HasValue)
                query = query.Where(e => e.UserId == userid.Value);

            var today = DateOnly.FromDateTime(DateTime.Now);

            var firstDayOfMonth = new DateOnly(today.Year, today.Month, 1);

            var totalExpenses = await query.SumAsync(e => e.Amount);

            var thisMonthExpenses = await query.Where(e => DateOnly.FromDateTime(e.Date) >= firstDayOfMonth).SumAsync(e => e.Amount);
            var todayExpenses = await query
       .Where(e => DateOnly.FromDateTime(e.Date) == today)
       .SumAsync(e => e.Amount);

            return new ExpensesDashboardDTO
            {
                TotalExpenses = totalExpenses,
                ThisMonthExpenses = thisMonthExpenses,
                TodayExpenses = todayExpenses
            };
        }

        public async Task<List<RecentExpenseDto>> GetRecentExpensesAsync(
    int take = 5,
    bool? room = null,
    int? userId = null)
        {
            var query = _context.Expenses
                .AsNoTracking()
                .AsQueryable();

            if (room.HasValue)
                query = query.Where(e => e.Room == room.Value);

            if (userId.HasValue)
                query = query.Where(e => e.UserId == userId.Value);

            return await query
                .OrderByDescending(e => e.Date)
                .Take(take)
                .Select(e => new RecentExpenseDto
                {
                    Name = e.Title,     
                    Amount = e.Amount,
                    Date = e.Date
                })
                .ToListAsync();
        }

    }
}
