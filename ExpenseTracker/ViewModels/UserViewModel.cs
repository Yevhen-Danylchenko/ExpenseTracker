using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseTracker.Models;
using ExpenseTracker.Services;
using ExpenseTracker.Views;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ExpenseTracker.ViewModels
{
    public partial class UserViewModel : ObservableObject
    {
        private readonly DataService _dataService;

        // Властивості користувача
        [ObservableProperty] private string username = string.Empty;
        [ObservableProperty] private string email = string.Empty;
        [ObservableProperty] private string password = string.Empty;
        [ObservableProperty] private string confirmPassword = string.Empty;

        // Властивості для нової витрати
        [ObservableProperty] private string newExpenseTitle = string.Empty;
        [ObservableProperty] private string newExpenseCategory = string.Empty;
        [ObservableProperty] private string newExpenseDescription = string.Empty;
        [ObservableProperty] private string newExpenseAmount = string.Empty;

        // Колекції
        [ObservableProperty] private ObservableCollection<User> users = new();
        [ObservableProperty] private ObservableCollection<Expenses> expenses = new();

        // Команди
        public IAsyncRelayCommand AddExpenseCommand { get; }
        public IAsyncRelayCommand LoadExpensesCommand { get; }

        public IAsyncRelayCommand OnLoginClickedCommand { get; }

        public UserViewModel()
        {
            _dataService = new DataService();

            AddExpenseCommand = new AsyncRelayCommand(AddExpenseAsync);
            LoadExpensesCommand = new AsyncRelayCommand(LoadExpensesAsync);

            // Команда для переходу на сторінку LoginPage через Shell
            OnLoginClickedCommand = new AsyncRelayCommand(async () =>
            {
                await Shell.Current.GoToAsync(nameof(LoginPage));
            });

        }

        // Додавання нового користувача
        [RelayCommand]
        public async Task AddUserAsync()
        {
            if (Password != ConfirmPassword)
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Паролі не співпадають", "OK");
                return;
            }

            var newUser = new User
            {
                Username = Username,
                Email = Email,
                Password = Password
            };

            Users.Add(newUser);
            await _dataService.SaveUsersAsync(Users.ToList());

            await Application.Current.MainPage.DisplayAlert("Успіх", "Користувача додано", "OK");
        }

        // Завантаження імені користувача
        [RelayCommand]
        public async Task LoadUserNameAsync()
        {
            string? savedEmail = Preferences.Get("LoggedInUserEmail", string.Empty);
            if (!string.IsNullOrEmpty(savedEmail))
            {
                var userName = await _dataService.GetUserNameAsync(savedEmail);
                Username = userName ?? "Гість";
            }
            else
            {
                Username = "Гість";
            }
        }

        // Завантаження списку користувачів
        [RelayCommand]
        public async Task LoadUsersAsync()
        {
            var loadedUsers = await _dataService.LoadUsersAsync();
            Users.Clear();
            foreach (var user in loadedUsers)
            {
                Users.Add(user);
            }
        }

        // Додавання витрати
        private async Task AddExpenseAsync()
        {
            if (!decimal.TryParse(NewExpenseAmount, out var amount))
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Введіть коректну суму", "OK");
                return;
            }

            var expense = new Expenses
            {
                Title = NewExpenseTitle,
                Category = NewExpenseCategory,
                Description = NewExpenseDescription,
                Amount = amount,
                Date = DateTime.Now
            };

            Expenses.Add(expense);
            await _dataService.SaveExpensesAsync(Expenses.ToList());

            // Очистити поля після додавання
            NewExpenseTitle = string.Empty;
            NewExpenseCategory = string.Empty;
            NewExpenseDescription = string.Empty;
            NewExpenseAmount = string.Empty;
        }

        // Завантаження витрат
        private async Task LoadExpensesAsync()
        {
            var list = await _dataService.LoadExpensesAsync();
            Expenses.Clear();
            foreach (var exp in list)
            {
                Expenses.Add(exp);
            }
        }
    }
}


