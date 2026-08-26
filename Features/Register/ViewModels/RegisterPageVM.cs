using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiApp1.Features.Register.ViewModels;

public partial class RegisterPageVM : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSubmit))]
    private bool _isBusy;

    public bool CanSubmit => !_isBusy;

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    public async Task Register()
    {
        if (IsBusy) return;

        try {
            IsBusy = true;

            // 通信処理時間のダミー
            await Task.Delay(2000);

            var navigationParameters = new Dictionary<string, object>
            {
                { "Name", Name }
            };

            await Shell.Current.GoToAsync("RegisterResultPage", navigationParameters);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
