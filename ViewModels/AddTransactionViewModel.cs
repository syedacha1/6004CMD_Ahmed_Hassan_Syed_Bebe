using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using System.Collections.ObjectModel;
using FinanceApp.Models;
using FinanceApp.Services;

namespace FinanceApp.ViewModels
{
    [QueryProperty(nameof(IncomingTransaction), "Transaction")]
    public partial class AddTransactionViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private readonly CurrencyService _currencyService;
        private int _existingId = 0;
        private double _usdRate = 0;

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

        [ObservableProperty]
        private string _convertedAmountLabel = string.Empty;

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

        public AddTransactionViewModel(DatabaseService databaseService, CurrencyService currencyService)
        {
            _databaseService = databaseService;
            _currencyService = currencyService;

            Title = "Add Transaction";
            Categories = new ObservableCollection<string>
            {
                "Food", "Shopping", "Transport", "Rent", "Salary", "General"

            };

            SaveTransactionCommand.NotifyCanExecuteChanged();

            LoadRatesAsync();
        }

        private async void LoadRatesAsync()
        {
            var result = await _currencyService.GetLatestRatesAsync();
            if (result != null && result.Conversion_Rates.ContainsKey("USD"))
            {
                _usdRate = result.Conversion_Rates["USD"];
            }
        }

        partial void OnAmountChanged(string value)
        {
            if (decimal.TryParse(value, out decimal gbpAmount) && _usdRate > 0)
            {
                double usdAmount = (double)gbpAmount * _usdRate;
                ConvertedAmountLabel = $"= ${usdAmount:F2} (USD)";
            }
            else
            {
                ConvertedAmountLabel = string.Empty;
            }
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

            var toast = Toast.Make("Transaction Saved", ToastDuration.Short, 14);
            await toast.Show();

            await Shell.Current.GoToAsync("..");

        }

        [RelayCommand]
        private async Task Cancel()
        {
            await Shell.Current.GoToAsync("..");
        }
    }

}