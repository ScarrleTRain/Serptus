using SadConsole.Input;

namespace Serptus.App.Scenes
{
    internal class RootScreen : ScreenObject
    {
        private ScreenSurface _map;
        private GameObject _controlledObject;

        public RootScreen()
        {
            // Create a surface that's the same size as the screen.
            _map = new ScreenSurface(GameSettings.GAME_WIDTH, GameSettings.GAME_HEIGHT - 5);
            _map.UseMouse = false;

            // Create a rectangle box that has a violet foreground and black background.
            // Characters are reset to 0 and mirroring is set to none. FillWithRandomGarbage will
            // select random characters and mirroring, so this resets it within the box.
            _map.Fill(new Rectangle(3, 3, 23, 3), Color.Violet, Color.Black, 0, Mirror.None);

            // Print some text at (4, 4) using the foreground and background already there (violet and black)
            _map.Print(4, 4, "Hello from SadConsole");

            _map.DrawCircle(new Rectangle(5, 8, 16, 8), ShapeParameters.CreateFilled(new ColoredGlyph(Color.Black, Color.Red, 65), new ColoredGlyph(Color.White, Color.Yellow)));

            _map.DrawLine(new Point(2, 20), new Point(2, 20), '#');

            FillBackground();

            // Add _mainSurface as a child object of this one. This object, RootScreen, is a simple object
            // and doesn't display anything itself. Since _mainSurface is going to be a child of it, _mainSurface
            // will be displayed.
            Children.Add(_map);

            _controlledObject = new GameObject(new ColoredGlyph(Color.Black, Color.White, '@'), _map.Surface.Area.Center, _map);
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
        }
    }
}