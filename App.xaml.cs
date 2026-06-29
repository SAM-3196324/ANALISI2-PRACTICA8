using Microsoft.Extensions.DependencyInjection;

namespace ANALISI2_3196324;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var navigationPage = new NavigationPage(new MainPage())
		{
			BarBackgroundColor = Color.FromArgb("#0B2F24"),
			BarTextColor = Color.FromArgb("#D6B45A")
		};

		return new Window(navigationPage);
	}
}
