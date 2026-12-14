using Serptus.Core.Terrain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.Rendering
{
    internal class TerrainAppearance
    {
        public required Color Foreground { get; set; }
        public required Color Background { get; set; }
        public int Glyph { get; set; }
        public List<int>? GlyphSet { get; set; }
        public List<TerrainType>? ConnectedTileTypes { get; set; }
        public required TerrainType Type { get; set; }
    }
}
