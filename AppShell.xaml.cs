using MauiApp1.Features.Register.Views;

namespace MauiApp1;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("RegisterResultPage", typeof(RegisterResultPage));
	}
}
