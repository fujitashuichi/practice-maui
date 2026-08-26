using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiApp1.Features.Register.ViewModels;

[QueryProperty(nameof(Name), "Name")]
public partial class RegisterResultPageVM : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;
}
