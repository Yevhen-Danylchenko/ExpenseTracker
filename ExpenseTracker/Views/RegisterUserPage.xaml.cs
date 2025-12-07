using System.Threading.Tasks;

namespace ExpenseTracker.Views;

public partial class RegisterUserPage : ContentPage
{
	public RegisterUserPage()
	{
		InitializeComponent();
	}

    private async void OnLoginClickedAsync(object sender, EventArgs e)
    {
        // Сторінка входу користувача
        await Shell.Current.GoToAsync(nameof(LoginPage));
    }    
}