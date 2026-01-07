using GrayRaven.MAUI.ViewModels;

namespace GrayRaven.MAUI.Views;

public partial class CharacterDetailsPage : ContentPage
{
	public CharacterDetailsPage(CharacterDetailsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
