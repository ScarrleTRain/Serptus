using Serptus.Core.Terrain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.Rendering
{
    internal class AppearanceTable
    {
        public static TerrainAppearance GetTerrainAppearance(TerrainType terrainType)
        {
            return Registry[(int)terrainType];
        }

        private static readonly List<int> WallGlyphSet = new() // Up 0001, Right 0010, Down 0100, Left 1000
        {
            254,    // ■   none    0000 (actually custom glyph)
            186,    // ║   U       0001
            205,    // ═   R       0010
            200,    // ╚   U R     0011
            186,    // ║   D       0100
            186,    // ║   U D     0101
            201,    // ╔   R D     0110
            204,    // ╠   U R D   0111
            205,    // ═   L       1000
            188,    // ╝   U L     1001
            205,    // ═   L R     1010
            202,    // ╩   U R L   1011
            187,    // ╗   D L     1100
            185,    // ╣   U D L   1101
            203,    // ╦   R D L   1110
            206     // ╬   all     1111
        };

        private static readonly List<TerrainType> WallConnectedTileTypes = new()
        {
            TerrainType.CaveWall,
            TerrainType.WoodWall
        };

        private static TerrainAppearance[] Registry =
        {
            new TerrainAppearance()
            {
                Foreground = Color.DarkGray,
                Background = Color.Black,
                Glyph = 250,
                Type = TerrainType.CaveFloor
            },
            new TerrainAppearance()
            {
                Foreground = Color.DarkGray,
                Background = Color.Black,
                Glyph = 177,
                Type = TerrainType.CaveWall
            },
            new TerrainAppearance()
            {
                Foreground = Color.LightGray,
                Background = Color.Black,
                GlyphSet = WallGlyphSet,
                ConnectedTileTypes = WallConnectedTileTypes,
                Type = TerrainType.StoneWall
            },
            new TerrainAppearance()
            {
                Foreground = Color.SandyBrown,
                Background = Color.Black,
                Glyph = 250,
                Type = TerrainType.WoodFloor
            },
            new TerrainAppearance()
            {
                Foreground = Color.SandyBrown,
                Background = Color.Black,
                GlyphSet = WallGlyphSet,
                ConnectedTileTypes = WallConnectedTileTypes,
                Type = TerrainType.WoodWall
            }
        };
    }
}
