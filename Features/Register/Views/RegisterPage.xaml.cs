using MauiApp1.Core.Features.Register.ViewModels;

namespace MauiApp1.Features.Register.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
        BindingContext = new RegisterPageVM();
    }
}
