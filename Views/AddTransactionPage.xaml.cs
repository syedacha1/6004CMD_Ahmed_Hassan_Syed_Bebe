using FinanceApp.ViewModels;
using FinanceApp.Services;

namespace FinanceApp.Views;

public partial class AddTransactionPage : ContentPage
{
    public AddTransactionPage(AddTransactionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}