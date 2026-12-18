using Serptus.Core.Map;
using Serptus.MapGen;
using Serptus.Rendering;

namespace Serptus.App.Scenes
{
    internal class RootScreen : ScreenObject
    {
        private ScreenSurface _map;
        private ScreenSurface _status;

        public RootScreen()
        {
            // Create a surface that's the same size as the screen.
            _map = new ScreenSurface(GameSettings.GAME_WIDTH, GameSettings.GAME_HEIGHT - 5);

            Random rng = new();
            int seed = rng.Next();

            MapSettings settings = new(GameSettings.GAME_WIDTH, GameSettings.GAME_HEIGHT - 5, seed);
            MapGenerator generator = new MapGenerator(settings);

            GameMap mapOfGame = generator.Generate();

            MapRenderer.Render(mapOfGame, _map);

            _status = new ScreenSurface(GameSettings.GAME_WIDTH - 2, 5)
            {
                Position = new Point(1, GameSettings.GAME_HEIGHT - 5)
            };
            _status.Print(0, 0, $"Seed: {settings.Seed}".PadLeft(_status.Surface.Width));

            // Add _mainSurface as a child object of this one. This object, RootScreen, is a simple object
            // and doesn't display anything itself. Since _mainSurface is going to be a child of it, _mainSurface
            // will be displayed.
            Children.Add(_map);
            Children.Add(_status);
        }

        private void FillBackground()
        {
            Color[] colours = [Color.LightBlue, Color.Blue, Color.BlueViolet, Color.Violet];
            float[] colourStops = [0f, 0.33f, 0.66f, 1f];

            Algorithms.GradientFill(_map.FontSize,
                _map.Surface.Area.Center,
                _map.Surface.Width / 3,
                0,
                _map.Surface.Area,
                new Gradient(colours, colourStops),
                (x, y, colour) => _map.Surface[x, y].Background = colour);
        }
        /*
        public override bool ProcessKeyboard(Keyboard keyboard)
        {
            bool handled = false;

            if(keyboard.IsKeyPressed(Keys.Up))
            {
                _controlledObject.Move(_controlledObject.Position + Direction.Up, _map);
                handled = true;
            }
            else if (keyboard.IsKeyPressed(Keys.Down))
            {
                _controlledObject.Move(_controlledObject.Position + Direction.Down, _map);
                handled = true;
            }

            if (keyboard.IsKeyPressed(Keys.Left))
            {
                _controlledObject.Move(_controlledObject.Position + Direction.Left, _map);
                handled = true;
            }
            else if (keyboard.IsKeyPressed(Keys.Right))
            {
                _controlledObject.Move(_controlledObject.Position + Direction.Right, _map);
                handled = true;
            }

            return handled;
        }*/
    }
}