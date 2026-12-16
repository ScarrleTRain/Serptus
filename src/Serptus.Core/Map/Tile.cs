using Serptus.Core.Terrain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.Core.Map
{
    public class Tile
    {
        public Tile(TerrainType type)
        {
            Type = type;
        }

        public Tile(int type)
        {
            int numberOfTerrainTypes = Enum.GetNames<TerrainType>().Length;
            if (type < numberOfTerrainTypes)
                Type = (TerrainType)type;
            else
                throw new Exception($"The index of a type you entered ({type}) is larger than the available types of terrain ({numberOfTerrainTypes}).");
        }

        public TerrainType Type { get; set; }


    }
}
