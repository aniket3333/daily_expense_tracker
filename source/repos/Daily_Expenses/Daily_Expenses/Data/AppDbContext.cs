
using Daily_Expenses.Models;
using Microsoft.EntityFrameworkCore;

namespace Daily_Expenses.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Users> users { get; set; }

    }
}
