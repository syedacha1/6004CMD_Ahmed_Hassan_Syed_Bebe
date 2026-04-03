using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace FinanceApp.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        [ObservableProperty]
        private decimal _totalBalance;

        [ObservableProperty]
        private decimal _totalIncome;

        [ObservableProperty]
        private decimal _totalExpense;

        public ObservableCollection<string> RecentTransactions { get; set; }

        public DashboardViewModel()
        {
            Title = "Dashboard";
            RecentTransactions = new ObservableCollection<string>();
            LoadMockData();
        }

        private void LoadMockData()
        {
            TotalBalance = 1250.50m;
            TotalIncome = 3000.00m;
            TotalExpense = 1749.50m;

            RecentTransactions.Add("Groceries - £25.00");
            RecentTransactions.Add("Salary - £2000.00");
            RecentTransactions.Add("Rent - £750.00");
            RecentTransactions.Add("Internet - £30.00");
        }

        [RelayCommand]
        private async Task GoToAddTransaction()
        {
            await Shell.Current.DisplayAlert("Coming Soon", "The add transaction page will be built next.", "ok");
    
        }
    }
}