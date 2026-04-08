using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using FinanceApp.Models;
using FinanceApp.Services;

namespace FinanceApp.ViewModels
{
    public partial class AddTransactionViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string _transactionTitle = string.Empty;

        [ObservableProperty]
        private string _amount = string.Empty;

        [ObservableProperty]
        private string _selectedCategory = "General";

        [ObservableProperty]
        private DateTime _selectedDate = DateTime.Now;

        [ObservableProperty]
        private bool _isExpense = true;

        public ObservableCollection<string> Categories { get; set; }

        public AddTransactionViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Add Transaction";
            Categories = new ObservableCollection<string>
            {
                "Food", "Shopping", "Transport", "Rent", "Salary", "General"
            };
        }

        [RelayCommand]
        private async Task SaveTransaction()
        {
            if (string.IsNullOrWhiteSpace(TransactionTitle))
            {
                await Shell.Current.DisplayAlert("Required", "Please enter a title for the transaction.", "ok");
                return;
            }

            if (!decimal.TryParse(Amount, out decimal parsedAmount))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter a valid amount.", "ok");
                return;
            }

            if (parsedAmount <= 0)
            {
                await Shell.Current.DisplayAlert("Invalid Amount", "The amount must be greater than zero.", "ok");
                return;
            }

            var newTransaction = new Transaction
            {
                Title = TransactionTitle,
                Amount = parsedAmount,
                Category = SelectedCategory,
                Date = SelectedDate,
                IsExpense = IsExpense
            };

            await _databaseService.SaveTransactionAsync(newTransaction);

            await Shell.Current.DisplayAlert("Success", "Transaction Saved.", "ok");

            await Shell.Current.GoToAsync("..");

        }

        [RelayCommand]
        private async Task Cancel()
        {
            await Shell.Current.GoToAsync("..");
        }
    }

}