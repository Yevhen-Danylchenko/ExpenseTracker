using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseTracker.Models;
using ExpenseTracker.Services;
using ExpenseTracker.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ExpenseTracker.ViewModels
{
    public partial class UserViewModel : ObservableObject
    {
        private readonly DataService dataService;
        public ICommand OnLoginClickedCommand { get; }
        [ObservableProperty]
        private ObservableCollection<User> users;
        [ObservableProperty] private string username = string.Empty;
        [ObservableProperty] private string email = string.Empty;
        [ObservableProperty] private string password = string.Empty;
        [ObservableProperty] private string confirmPassword = string.Empty;
        public UserViewModel()
        {
            dataService = new DataService();
            Users = new ObservableCollection<User>();
            
            OnLoginClickedCommand = new RelayCommand(async () =>
            {
                await Shell.Current.GoToAsync(nameof(LoginPage));
            });
            
        }
        [RelayCommand]
        public async Task AddUserAsync()
        {
            var newUser = new User
            {
                Username = Username,
                Email = Email,
                Password = Password
                // ConfirmPassword можна перевіряти тут, але не зберігати у моделі
            };

            if (Password != ConfirmPassword)
            {
                // Можна показати повідомлення користувачу
                await Application.Current.MainPage.DisplayAlert("Помилка", "Паролі не співпадають", "OK");
                return;
            }

            Users.Add(newUser);
            await dataService.SaveUsersAsync(new List<User>(Users));

            await Application.Current.MainPage.DisplayAlert("Успіх", "Користувача додано", "OK");

            //var users = await dataService.LoadUsersAsync();

            //if (Password != ConfirmPassword)
            //{
            //    await Application.Current.MainPage.DisplayAlert("Помилка", "Паролі не співпадають", "OK");
            //    return;
            //}

            //if (users.Any(u => u.Email == Email))
            //{
            //    await Application.Current.MainPage.DisplayAlert("Помилка", "Користувач з таким email вже існує", "OK");
            //    return;
            //}

            //var newUser = new User
            //{
            //    Username = Username,
            //    Email = Email,
            //    Password = Password
            //};

            //users.Add(newUser);
            //await dataService.SaveUsersAsync(users);

            //await Application.Current.MainPage.DisplayAlert("Успіх", "Користувача зареєстровано!", "OK");

            //await Shell.Current.GoToAsync(nameof(LoginPage));
        }

        [RelayCommand]
        public async Task LoadUserNameAsync()
        {
            string? savedEmail = Preferences.Get("LoggedInUserEmail", string.Empty);
            if (!string.IsNullOrEmpty(savedEmail))
            {
                var userName = await dataService.GetUserNameAsync(savedEmail);
                Username = userName ?? string.Empty;
            }
        }

        [RelayCommand]
        public async Task LoadUsersAsync()
        {
            var loadedUsers = await dataService.LoadUsersAsync();
            Users.Clear();
            foreach (var user in loadedUsers)
            {
                Users.Add(user);
            }
        }
    }    
}
