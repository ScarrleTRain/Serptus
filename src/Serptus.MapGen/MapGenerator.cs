using Serptus.Core.Map;
using Serptus.Core.Terrain;
using Serptus.MapGen.Algorithms;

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
            CellularAutomataCaves generator = new(Settings);
            List<TerrainType> map = generator.Generate();

            return new GameMap(Settings.Width, Settings.Height, map);
        }
    }
}
