using Microsoft.Extensions.Logging;
using GrayRaven.MAUI.Services;
using GrayRaven.MAUI.ViewModels;
using Microsoft.Extensions.Caching.Memory;

namespace GrayRaven.MAUI;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif
		
		builder.Services.AddSingleton<MainPage>();

		builder.Services.AddSingleton<PgrApiService>();
		builder.Services.AddSingleton<IMemoryCache, MemoryCache>();

		builder.Services.AddSingleton<CharactersViewModel>();
		builder.Services.AddTransient<CharacterDetailsViewModel>();

		return builder.Build();
	}
}