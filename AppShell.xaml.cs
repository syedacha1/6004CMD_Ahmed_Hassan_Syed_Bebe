namespace FinanceApp;

using FinanceApp.Views;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(RegistrationPage), typeof(RegistrationPage));
		Routing.RegisterRoute(nameof(AddTransactionPage), typeof(AddTransactionPage));
	}
}
