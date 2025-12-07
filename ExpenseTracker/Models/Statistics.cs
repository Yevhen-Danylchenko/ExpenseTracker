namespace ExpenseTracker.Models
{
    public class Statistics
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Balance => TotalIncome - TotalExpenses;

        public void AddIncome(decimal amount)
        {
            TotalIncome += amount;
        }

        public void AddExpense(decimal amount)
        {
            TotalExpenses += amount;
        }

        public void AddBalance(decimal amount) {
            TotalIncome += amount;
        }
    }
}
