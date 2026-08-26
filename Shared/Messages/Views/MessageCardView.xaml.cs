
namespace MauiApp1.Shared.Messages.Views;

public partial class MessageCardView : ContentView
{
    public static readonly BindableProperty MessageProperty =
        BindableProperty.Create(
            nameof(Message),
            typeof(string),
            typeof(MessageCardView)
        );

    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }


    public static readonly BindableProperty PrimaryColorProperty =
        BindableProperty.Create(
            nameof(PrimaryColor),
            typeof(Color),
            typeof(MessageCardView),
            Colors.Black,
            propertyChanged: OnMessageChanged
        );

    public Color PrimaryColor
    {
        get => (Color)GetValue(PrimaryColorProperty);
        set => SetValue(PrimaryColorProperty, value);
    }



    private static void OnMessageChanged(BindableObject bindable, object oldValue, object newValue)
    {
        System.Diagnostics.Debug.WriteLine($"[DebugMessage] Old: {oldValue}, New: {newValue}");
    }

    public MessageCardView()
    {
        InitializeComponent();
    }
}