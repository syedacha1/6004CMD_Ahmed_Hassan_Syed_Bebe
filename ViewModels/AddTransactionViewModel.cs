using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using FinanceApp.Models;
using FinanceApp.Services;

namespace FinanceApp.ViewModels
{
    [QueryProperty(nameof(IncomingTransaction), "Transaction")]
    public partial class AddTransactionViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private int _existingId = 0;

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

        private Transaction _incomingTransaction;
        public Transaction IncomingTransaction
        {
            get => _incomingTransaction;
            set
            {
                _incomingTransaction = value;
                if (value != null)
                {
                    TransactionTitle = value.Title;
                    Amount = value.Amount.ToString();
                    SelectedCategory = value.Category;
                    SelectedDate = value.Date;
                    IsExpense = value.IsExpense;
                    _existingId = value.Id;
                    Title = "Edit Transaction";
                }
            }
        }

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

            var transactiontoSave = new Transaction
            {
                Id = _existingId,
                Title = TransactionTitle,
                Amount = parsedAmount,
                Category = SelectedCategory,
                Date = SelectedDate,
                IsExpense = IsExpense
            };

            await _databaseService.SaveTransactionAsync(transactiontoSave);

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