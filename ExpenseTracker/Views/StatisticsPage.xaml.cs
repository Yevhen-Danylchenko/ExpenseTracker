using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Views
{
    public partial class StatisticsPage : ContentPage
    {
        public StatisticsPage()
        {
            InitializeComponent();
            BindingContext = new StatisticsViewModel();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is StatisticsViewModel vm)
            {
                await vm.LoadStatisticsAsync();
            }
        }

        private async void OnOpenMainClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainPage"); // головне меню
        }

        private async void OnOpenExpensesClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ExpenseListPage)); // список витрат
        }
    }
}

