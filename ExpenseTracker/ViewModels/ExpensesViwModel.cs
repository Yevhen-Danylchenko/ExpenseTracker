using ExpenseTracker.Models;
using ExpenseTracker.Services;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ExpenseTracker.ViewModels
{
    public partial class ExpensesViewModel : ObservableObject
    {
        private readonly DataService _dataService;

        // Колекція витрат
        [ObservableProperty]
        private ObservableCollection<Expenses> expenses;

        public ExpensesViewModel()
        {
            _dataService = new DataService();
            // Ініціалізація колекції витрат
            Expenses = new ObservableCollection<Expenses>();
            // Ініціалізація команди завантаження витрат
            LoadExpensesCommand = new AsyncRelayCommand(LoadExpensesAsync);
        }

        // Команда для завантаження витрат
        public IAsyncRelayCommand LoadExpensesCommand { get; }

        private async Task LoadExpensesAsync()
        {
            var list = await _dataService.LoadExpensesAsync();

            // очищаємо колекцію перед оновленням
            Expenses.Clear();

            foreach (var exp in list)
            {
                Expenses.Add(exp);
            }
        }
    }
}
