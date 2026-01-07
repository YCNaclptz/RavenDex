using GrayRaven.MAUI.Views;

namespace GrayRaven.MAUI;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(CharacterDetailsPage), typeof(CharacterDetailsPage));
	}
}