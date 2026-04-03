using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FinanceApp.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public LoginViewModel()
        {
            Title = "Login";
        }

        [RelayCommand]
        private async Task Login()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Please enter your Username and Password.";
                    return;
                }

                if (Username == "admin" && Password == "1234")
                {
                    await Shell.Current.DisplayAlert("Success", "Welcome to FinanceApp!", "OK");
                    await Shell.Current.GoToAsync("//DashboardPage");
                }
                else
                {
                    ErrorMessage = "Invalid Login. Hint: admin / 1234";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
        [RelayCommand]
        private async Task GoToRegistration()
        {
            await Shell.Current.GoToAsync("RegistrationPage");
        }
    }
}