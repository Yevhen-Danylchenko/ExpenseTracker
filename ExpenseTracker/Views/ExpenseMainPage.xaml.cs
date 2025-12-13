using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Views;

public partial class ExpenseMainPage : ContentPage
{
    public ExpenseMainPage()
    {
        InitializeComponent();
        // Встановлення BindingContext на UserViewModel
        BindingContext = new UserViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Завантаження даних користувача при появі сторінки
        if (BindingContext is UserViewModel vm)
        {
            _ = vm.LoadUsersAsync();
            _ = vm.LoadUserNameAsync();
            _ = vm.LoadExpensesCommand.ExecuteAsync(null);
        }
    }

    // Обробник натискання кнопки для переходу на сторінку зі списком витрат
    private async void OnOpenExpensesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ExpenseListPage());
    }

    // Обробник натискання кнопки для переходу на сторінку зі статистикою витрат
    private async void OnOpenStatisticsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new StatisticsPage());
    }

}