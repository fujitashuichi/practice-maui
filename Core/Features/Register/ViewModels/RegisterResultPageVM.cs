using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiApp1.Core.Features.Register.ViewModels;

[QueryProperty(nameof(Name), "Name")]
public partial class RegisterResultPageVM : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;
}
