using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using FinanceApp.Views;
using FinanceApp.Services;
using FinanceApp.Models;
using Microcharts;
using SkiaSharp;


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

        [ObservableProperty]
        private Chart _categoryChart;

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

            CategoryChart = null;
            await Task.Delay(50);
        
            var expenseTransactions = transactions.Where(t => t.IsExpense).ToList();

            DonutChart tempChart = null;

            if (expenseTransactions.Any())
            {
                var chartEntries = expenseTransactions
                    .GroupBy(t => t.Category.Trim().ToLower())
                    .Select(group =>
                    {
                        var originalName= group.First().Category.Trim();

                        return new ChartEntry((float)group.Sum(t => t.Amount))
                        {
                            Label = group.First().Category.Trim(),
                            ValueLabel = group.Sum(t => t.Amount).ToString("£0.00"),
                            Color = GetColorForCategory(originalName)
                        };
                    })
                    .ToList();

                tempChart = new DonutChart
                {
                    Entries = chartEntries,
                    LabelTextSize = 24,
                    BackgroundColor = SKColors.Transparent,
                    LabelMode = LabelMode.RightOnly,
                    Margin=20,
                    HoleRadius= 0.7f,
                };
            }
        
            CategoryChart = tempChart;
        }

        private SKColor GetColorForCategory(string category)
        {
            return category switch
            {
                "Food" => SKColor.Parse("#FF5733"),
                "Shopping" => SKColor.Parse("#33FF57"),
                "Transport" => SKColor.Parse("#3357FF"),
                "Rent" => SKColor.Parse("#FF33A1"),
                "Salary" => SKColor.Parse("#F3FF33"),
                "General" => SKColor.Parse("#9B59B6"),
                _ => SKColor.Parse("#CCCCCC")
            };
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

        [RelayCommand]
        private async Task GoToEditTransaction(Transaction transaction)
        {
            if (transaction == null) return;

            var navigationParameter = new Dictionary<string, object>
            {
                { "Transaction", transaction }
            };

            await Shell.Current.GoToAsync(nameof(Views.AddTransactionPage), navigationParameter);
        }
    }
}