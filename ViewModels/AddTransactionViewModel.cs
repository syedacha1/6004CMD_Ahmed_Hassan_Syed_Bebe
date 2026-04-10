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
        [NotifyCanExecuteChangedFor(nameof(SaveTransactionCommand))]
        private string _transactionTitle = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveTransactionCommand))]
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

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(TransactionTitle) &&
                    decimal.TryParse(Amount, out decimal val) &&
                    val > 0;
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private async Task SaveTransaction()
        {
            decimal.TryParse(Amount, out decimal parsedAmount);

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

            await Shell.Current.GoToAsync("..");

        }

        [RelayCommand]
        private async Task Cancel()
        {
            await Shell.Current.GoToAsync("..");
        }
    }

}