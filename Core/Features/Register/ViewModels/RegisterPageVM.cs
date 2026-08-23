using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiApp1.Core.Features.Register.ViewModels;

public partial class RegisterPageVM : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;


    [RelayCommand]
    public async Task Register()
    {
        var navigationParameters = new Dictionary<string, object>
        {
            { "Name", Name }
        };

        await Shell.Current.GoToAsync("RegisterResultPage", navigationParameters);
    }
}
