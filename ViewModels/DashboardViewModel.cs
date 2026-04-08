using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using FinanceApp.Views;
using FinanceApp.Services;
using FinanceApp.Models;


namespace FinanceApp.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private decimal _totalBalance;

        [ObservableProperty]
        private decimal _totalIncome;

        [ObservableProperty]
        private decimal _totalExpense;

        public ObservableCollection<Transaction> RecentTransactions { get; set; }

        public DashboardViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Dashboard";
            RecentTransactions = new ObservableCollection<Transaction>();
        }

        [RelayCommand]
        public async Task LoadData()
        {
                var transactions = await _databaseService.GetTransactionsAsync();

                RecentTransactions.Clear();
                decimal income = 0;
                decimal expenses = 0;

                foreach (var t in transactions)
                {
                    RecentTransactions.Add(t);

                    if (t.IsExpense)
                        expenses += t.Amount;
                    else
                        income += t.Amount;
                }

                TotalIncome = income;
                TotalExpense = expenses;
                TotalBalance = income - expenses;
        }

        [RelayCommand]
        private async Task DeleteTransaction(Transaction transaction)
        {
            if (transaction == null) return;
            bool answer = await Shell.Current.DisplayAlert("Delete", $"Are you sure you want to delete '{transaction.Title}'?", "Yes", "No");

            if(answer)
            {
                await _databaseService.DeleteTransactionAsync(transaction);

                await LoadData();
            }
        }

        [RelayCommand]
        private async Task GoToAddTransaction()
        {
            await Shell.Current.GoToAsync(nameof(Views.AddTransactionPage));
    
        }
    }
}