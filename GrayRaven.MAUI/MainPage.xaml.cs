using GrayRaven.MAUI.ViewModels;

namespace GrayRaven.MAUI;

public partial class MainPage : ContentPage
{
	private readonly CharactersViewModel _viewModel;

	public MainPage(CharactersViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.InitialLoadCommand.ExecuteAsync(null);
	}
}

