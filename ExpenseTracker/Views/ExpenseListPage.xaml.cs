using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Views;

public partial class ExpenseListPage : ContentPage
{
	public ExpenseListPage()
	{
		InitializeComponent();

        // Встановлення BindingContext на UserViewModel
        if (BindingContext is UserViewModel vm)
        {
            _ = vm.LoadExpensesCommand.ExecuteAsync(null);
        }
    }

    private async void OnOpenMainClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ExpenseMainPage());
    }

    private async void OnOpenStatisticsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new StatisticsPage());
    }

}