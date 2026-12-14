using SadConsole.Input;

namespace Serptus.App.Scenes
{
    internal class RootScreen : ScreenObject
    {
        private ScreenSurface _map;

        public RootScreen()
        {
            // Create a surface that's the same size as the screen.
            _map = new ScreenSurface(GameSettings.GAME_WIDTH, GameSettings.GAME_HEIGHT - 5);
            _map.UseMouse = false;

            ColoredGlyph test = new(
                Color.AnsiBlack,
                Color.Red,
                100,
                Mirror.None
            );

            _map.SetGlyph(0, 0, test.Glyph, test.Foreground, test.Background, test.Mirror);


            // Add _mainSurface as a child object of this one. This object, RootScreen, is a simple object
            // and doesn't display anything itself. Since _mainSurface is going to be a child of it, _mainSurface
            // will be displayed.
            Children.Add(_map);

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