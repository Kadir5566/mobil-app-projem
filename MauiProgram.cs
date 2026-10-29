using Microsoft.Extensions.Logging;
using App.Services;

namespace App;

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
			});

		builder.Services.AddMauiBlazorWebView();

		// RPG & Tamagotchi Game Services
		builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
		builder.Services.AddSingleton<IGameStateService, GameStateService>();
		builder.Services.AddSingleton<IQuestService, QuestService>();
		builder.Services.AddSingleton<IDungeonService, DungeonService>();
		builder.Services.AddSingleton<IInventoryService, InventoryService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
