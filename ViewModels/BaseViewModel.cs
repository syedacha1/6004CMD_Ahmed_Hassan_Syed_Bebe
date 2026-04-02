using CommunityToolkit.Mvvm.ComponentModel;

namespace FinanceApp.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _title;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool _isBUSY;
    
        public bool IsNotBusy => !IsNotBusy;

    }
}