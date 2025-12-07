using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Views;

public partial class ExpenseMainPage : ContentPage
{
	public ExpenseMainPage()
	{
		InitializeComponent();
        BindingContext = new UserViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is UserViewModel vm)
        {
            _ = vm.LoadUsersAsync();
            _ = vm.LoadUserNameAsync();
        }
    }


}