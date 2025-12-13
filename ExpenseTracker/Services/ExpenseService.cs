using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    public class ExpenseService
    {
        private readonly List<Expense> _expenses = new();

        public IEnumerable<Expense> GetAllExpenses()
        {
            return _expenses;
        }

        public void AddExpense(Expense expense)
        {
            _expenses.Add(expense);
        }

        public decimal GetTotalExpenses()
        {
            return _expenses.Sum(e => e.Amount);
        }

        public Dictionary<string, decimal> GetCategoryTotals()
        {
            return _expenses
                .GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
        }
    }
}
