using Serptus.Core.Map;
using Serptus.Core.Terrain;

namespace Serptus.Rendering
{
    internal class MapRenderer
    {
        public static void Render(GameMap map, ScreenSurface screen)
        {
            for (int y = 0; y < screen.Height; y++)
            {
                for (int x = 0; x < screen.Width; x++)
                {
                    if (x == 0 || x == screen.Width - 1 || y == 0 || y == screen.Height - 1)
                    {
                        map.SetTile(x, y, new(TerrainType.WoodWall));
                    } 
                } 
            } 

            for (int y = 0; y < screen.Height; y++)
            {
                for (int x = 0; x < screen.Width; x++)
                {

                    Tile currentTile = map.GetTile(x, y);
                    TerrainAppearance currentTerrainAppearance = AppearanceTable.GetTerrainAppearance(currentTile.Type);

                    if (currentTerrainAppearance.GlyphSet != null && currentTerrainAppearance.ConnectedTileTypes != null)
                    {
                        int mask = GetTileMask(x, y, currentTerrainAppearance.ConnectedTileTypes, screen.Width, screen.Height, map);

                        screen.SetGlyph(x, y, currentTerrainAppearance.GlyphSet[mask], currentTerrainAppearance.Foreground, currentTerrainAppearance.Background);
                    }
                    else
                    {
                        screen.SetGlyph(x, y, currentTerrainAppearance.Glyph, currentTerrainAppearance.Foreground, currentTerrainAppearance.Background);
                    }
                }
            }
        }

        public static bool HasConnectedTile(int x, int y, List<TerrainType> connectedTileTypes, int width, int height, GameMap map)
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
                return false;

            Tile neighboringTile = map.GetTile(x, y);
            return connectedTileTypes.Contains(neighboringTile.Type);
        }

        public static int GetTileMask(int x, int y, List<TerrainType> connectedTileTypes, int width, int height, GameMap map)
        {
            int mask = 0;

            if (HasConnectedTile(x, y - 1, connectedTileTypes, width, height, map)) mask |= 1; // North (+1)
            if (HasConnectedTile(x + 1, y, connectedTileTypes, width, height, map)) mask |= 2; // East  (+2)
            if (HasConnectedTile(x, y + 1, connectedTileTypes, width, height, map)) mask |= 4; // South (+4)
            if (HasConnectedTile(x - 1, y, connectedTileTypes, width, height, map)) mask |= 8; // West  (+8)

            return mask;
        }
    }
}
