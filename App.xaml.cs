namespace MauiApp1;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
		{
			var e = args.ExceptionObject as Exception;
			System.Diagnostics.Debug.WriteLine($"[UnhandledException] {e?.Message}");
		};

		TaskScheduler.UnobservedTaskException += (sender, args) =>
		{
			System.Diagnostics.Debug.WriteLine($"[UnobservedTaskException] {args.Exception.Message}");
			args.SetObserved();
		};
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}