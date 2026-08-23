using MauiApp1.Core.Features.Home.ViewModels;

namespace MauiApp1.Features.Home.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		BindingContext = new MainPageVM();
	}
}
