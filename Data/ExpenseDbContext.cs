using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Models;

namespace ExpenseTracker.Data
{
    public class ExpenseDbContext : DbContext
    {
        public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options) : base(options)
        {
        }

        // Added the null! because the compiler needs this value to be non-nullable
        public DbSet<Expense> Expenses { get; set; } = null!; 
    }
}