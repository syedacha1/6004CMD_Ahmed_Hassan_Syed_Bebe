using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace FinanceApp.ViewModels
{
    public partial class AddTransactionViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _transactionTitle= string.Empty;

        [ObservableProperty]
        private string _amount = string.Empty;

        [ObservableProperty]
        private string _selectedCategory = "General";

        [ObservableProperty]
        private DateTime _selectedDate = DateTime.Now;

        [ObservableProperty]
        private bool _isExpense = true;

        public ObservableCollection<string> Categories { get; set; }

        public AddTransactionViewModel()
        {
            Title = "Add Transaction";
            Categories = new ObservableCollection<string>
            {
                "Food", "Shopping", "Transport", "Rent", "Salary", "General"
            };
        }

        [RelayCommand]
        private async Task SaveTransaction()
        {
            string type = IsExpense ? "Expense" : "Income";
            await Shell.Current.DisplayAlert("Saved", $"Saved {type}: {TransactionTitle} for £{Amount}", "ok");

            await Shell.Current.GoToAsync("..");

        }

        [RelayCommand]
        private async Task Cancel()
        {
            await Shell.Current.GoToAsync("..");
        }
    }

}