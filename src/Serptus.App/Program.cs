using SadConsole.Configuration;
using Serptus.App.Scenes;

Settings.WindowTitle = "Serptus";

Builder
    .GetBuilder()
    .SetWindowSizeInCells(GameSettings.GAME_WIDTH, GameSettings.GAME_HEIGHT)
    .SetStartingScreen<RootScreen>()
    .IsStartingScreenFocused(true)
    .ConfigureFonts("Fonts/Serptus.font")
    .Run();