using Microsoft.Extensions.Logging;
using GrayRaven.MAUI.Services;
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

		return builder.Build();
	}
}