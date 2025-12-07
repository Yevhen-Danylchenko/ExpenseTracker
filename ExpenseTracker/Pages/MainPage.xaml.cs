using ExpenseTracker.Models;
using ExpenseTracker.PageModels;

namespace ExpenseTracker.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}