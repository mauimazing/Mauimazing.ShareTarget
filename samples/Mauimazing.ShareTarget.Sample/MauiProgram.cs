#if DEBUG
using Microsoft.Extensions.Logging;
#endif

namespace Mauimazing.ShareTarget.Sample;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauimazingShareTarget()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("Manrope-Medium.ttf", "ManropeMedium");
				fonts.AddFont("Manrope-Bold.ttf", "ManropeBold");
				fonts.AddFont("Manrope-ExtraBold.ttf", "ManropeExtraBold");
			});

		builder.Services.AddSingleton<MainViewModel>();
		builder.Services.AddTransient<MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
