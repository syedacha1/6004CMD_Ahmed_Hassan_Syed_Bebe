using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using FinanceApp.Views;
using FinanceApp.Services;
using FinanceApp.Models;
using Microcharts;
using SkiaSharp;
using System.Diagnostics;


namespace FinanceApp.ViewModels
{
    public class TransactionGroup : List<Transaction>
    {
        public string DateTitle { get; set; }

        public TransactionGroup(string dateTitle, List<Transaction> transactions) : base(transactions)
        {
            DateTitle = dateTitle;
        }
    }

    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private UserStats _summaryStats = new();

        [ObservableProperty]
        private ObservableCollection<BudgetGoal> _monthlyBudgets = new();

        [ObservableProperty]
        private decimal _totalBalance;

        [ObservableProperty]
        private decimal _totalIncome;

        [ObservableProperty]
        private decimal _totalExpense;

        [ObservableProperty]
        private Chart _categoryChart;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
         private bool _isListEmpty;
        

        
        private List<Transaction> _allTransactions = new();
        public ObservableCollection<TransactionGroup> RecentTransactions { get; set; }


        partial void OnSearchTextChanged(string value) => ApplyFilters();


        public DashboardViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Dashboard";
            RecentTransactions = new ObservableCollection<TransactionGroup>();
        }

        [RelayCommand]
        public async Task LoadData()
        {
            var transactions = await _databaseService.GetTransactionsAsync();

            _allTransactions = transactions.OrderByDescending(t => t.Date).ToList();

            ApplyFilters();
        }

        [RelayCommand]
        public void ApplyFilters()
        {
            var filtered = _allTransactions.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(t => t.Title.ToLower().Contains(SearchText.ToLower()));
            }

            var filteredList = filtered.ToList();
            var groups = filteredList
                .GroupBy(t => t.Date.ToString("dd MMMM yyyy"))
                .Select(g => new TransactionGroup(g.Key, g.ToList()))
                .ToList();

            RecentTransactions.Clear();
            foreach (var group in groups) RecentTransactions.Add(group);
            
            IsListEmpty = !RecentTransactions.Any();
                        
            decimal income = _allTransactions.Where(t => !t.IsExpense).Sum(t => t.Amount);
            decimal expenses = _allTransactions.Where(t => t.IsExpense).Sum(t => t.Amount);

            SummaryStats = new UserStats
            {
                TotalIncome = income,
                TotalExpenses = expenses
            };

            TotalIncome = income;
            TotalExpense = expenses;
            TotalBalance = SummaryStats.Balance;

            UpdateBudgetGoals();

            UpdateChart(filteredList.Where(t => t.IsExpense).ToList());   
        }

        private void UpdateBudgetGoals()
        {
            MonthlyBudgets.Clear();

            var foodSpend = _allTransactions
                .Where(t => t.Category == "Food" && t.IsExpense)
                .Sum(t => t.Amount);

            MonthlyBudgets.Add(new BudgetGoal
            {
                CategoryName = "Food",
                TargetAmount = 200,
                CurrentSpending = foodSpend
            });
        }

        private async void UpdateChart(List<Transaction> expenseTransactions)
        {
            CategoryChart = null;
            await Task.Delay(50);

            if (expenseTransactions.Any())
            {
                var chartEntries = expenseTransactions
                    .GroupBy(t => t.Category.Trim().ToLower())
                    .Select(group =>
                    {
                        var originalName = group.First().Category.Trim();
                        return new ChartEntry((float)group.Sum(t => t.Amount))
                        {
                            Label = originalName,
                            ValueLabel = group.Sum(t => t.Amount).ToString("£0.00"),
                            Color = GetColorForCategory(originalName)
                        };
                    })
                    .ToList();
                CategoryChart = new DonutChart
                {
                    Entries = chartEntries,
                    LabelTextSize = 24,
                    BackgroundColor = SKColors.Transparent,
                    LabelMode = LabelMode.RightOnly,
                    Margin = 20,
                    HoleRadius = 0.7f,
                };
            }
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
        private async Task GoToAddTransaction() => await Shell.Current.GoToAsync(nameof(Views.AddTransactionPage));
    
        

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