using Serptus.Core.Map;
using Serptus.Core.Terrain;

namespace Serptus.MapGen
{
    public class MapGenerator
    {
        private MapSettings Settings;

        public MapGenerator(MapSettings settings)
        {
            Settings = settings;
        }

        public GameMap Generate()
        {
            GameMap map = new(Settings.Width, Settings.Height);

            for (int y = 0; y < Settings.Height; y++)
            {
                for (int x = 0; x < Settings.Width; x++)
                {
                    if (x == 0 || x == Settings.Width - 1 || y == 0 || y == Settings.Height - 1)
                    {
                        map.SetTile(x, y, new Tile(TerrainType.CaveWall));
                    }
                    else
                    {
                        map.SetTile(x, y, new Tile(TerrainType.CaveFloor));
                    }
                }
            }

            return map;
        }
    }
}
