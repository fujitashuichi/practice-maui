using MauiApp1.Core.Features.Register.ViewModels;

namespace MauiApp1.Features.Register.Views;

public partial class RegisterResultPage : ContentPage
{
    public RegisterResultPage()
    {
        InitializeComponent();
        BindingContext = new RegisterResultPageVM();
    }
}
