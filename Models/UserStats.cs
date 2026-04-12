namespace  FinanceApp.Models
{
    public class UserStats
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        
        public decimal Balance => TotalIncome - TotalExpenses;

        public double ExpensePercentage => TotalIncome > 0
            ? (double) (TotalExpenses / TotalIncome )
            : 0;
    }
}