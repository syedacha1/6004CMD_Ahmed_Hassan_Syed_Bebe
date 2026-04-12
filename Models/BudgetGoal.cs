namespace FinanceApp.Models
{
    public class BudgetGoal
    {
        public string CategoryName { get; set; }
         public decimal TargetAmount { get; set; }

         public decimal CurrentSpending { get; set; }

         public double Progress
        {
            get
            {
                if (TargetAmount <= 0) return 0;
                return (double) (CurrentSpending / TargetAmount); 
            }
        }

    public bool IsOverBudget => CurrentSpending > TargetAmount;
    }
}