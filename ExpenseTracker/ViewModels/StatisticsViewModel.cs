using ExpenseTracker.Models;
using ExpenseTracker.Services;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;

namespace ExpenseTracker.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly DataService _dataService;

        [ObservableProperty]
        private ObservableCollection<Expense> expenses = new();

        [ObservableProperty]
        private decimal totalExpenses;

        [ObservableProperty]
        private Dictionary<string, decimal> categoryTotals = new();

        public StatisticsViewModel()
        {
            _dataService = new DataService();
        }

        [RelayCommand]
        public async Task LoadStatisticsAsync()
        {
            var allExpenses = await _dataService.LoadExpensesAsync() ?? new List<Expense>();

            Expenses = new ObservableCollection<Expense>(allExpenses);
            TotalExpenses = Expenses.Any() ? Expenses.Sum(e => e.Amount) : 0;

            CategoryTotals = Expenses
                .GroupBy(e => string.IsNullOrEmpty(e.Category) ? "Без категорії" : e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
        }
    }
}
