using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseTracker.Views;
using System.Windows.Input;

namespace ExpenseTracker.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string password;

        // Команди
        public ICommand LoginCommand { get; }
        public ICommand OnRegisterClickedCommand { get; }

        public ICommand OnLoginCommand { get; }
        public LoginViewModel()
        {
            // Ініціалізація команд
            LoginCommand = new RelayCommand(OnLogin);
            OnRegisterClickedCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(RegisterUserPage));
            });
            OnLoginCommand = new RelayCommand(OnLogin);
        }

        // Метод для обробки входу
        private async void OnLogin()
        {
            // Перевірка email/password
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Заповніть всі поля", "OK");
                return;
            }

            // TODO: логіка входу (перевірка користувача в БД)
            await Application.Current.MainPage.DisplayAlert("Успіх", "Вхід виконано!", "OK");

            Preferences.Set("LoggedInUserEmail", Email);

            // Перехід на головну сторінку
            await Shell.Current.GoToAsync(nameof(ExpenseMainPage));
        }
    }
}
