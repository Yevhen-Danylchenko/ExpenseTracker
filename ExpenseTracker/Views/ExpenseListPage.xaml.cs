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
}