using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public decimal Amount { get; set; }

        [Required]
        public string Category { get; set; } = "";
        public DateTime Date { get; set; }
        public string UserId { get; set; } = "";
    }
}