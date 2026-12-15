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

        public ColoredGlyph Composite()
        {
            if (GlyphSet == null)
            {
                return new(Foreground, Background, Glyph);
            }
            else throw new Exception("This is an autotiled TerrainType, try Composite(int mask)");
        }

        public ColoredGlyph Composite(int mask)
        {
            if (GlyphSet != null)
            {
                return new(Foreground, Background, GlyphSet[mask]);
            }
            else throw new Exception("This is not an autotiled TerrainType, try Composite()");
        }
    }
}
