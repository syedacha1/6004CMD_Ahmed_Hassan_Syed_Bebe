using SQLite;

namespace FinanceApp.Models
{
    public class Transaction
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public decimal Amount { get; set; } 

        public string Category { get; set; } = "General";

        public DateTime Date { get; set; }

        public bool IsExpense { get ; set; } 
    }
}