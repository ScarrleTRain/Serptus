using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.Core.Terrain
{
    internal class TerrainRegistry
    {
        public static TerrainDefinition GetTerrainDefinition(TerrainType terrainType)
        {
            return Registry[(int)terrainType];
        }

        private static TerrainDefinition[] Registry =
        {
            new TerrainDefinition()
            {
                Name = "Cave Floor",
                IsWalkable = true,
                IsTransparent = true,
                Type = TerrainType.CaveFloor
            },
            new TerrainDefinition()
            {
                Name = "Cave Wall",
                IsWalkable = false,
                IsTransparent = false,
                Type = TerrainType.CaveWall
            },
            new TerrainDefinition()
            {
                Name = "Stone Wall",
                IsWalkable = false,
                IsTransparent = false,
                Type = TerrainType.StoneWall
            },
            new TerrainDefinition()
            {
                Name = "Wooden Floor",
                IsWalkable = true,
                IsTransparent = true,
                Type = TerrainType.WoodFloor
            },
            new TerrainDefinition()
            {
                Name = "Wooden Wall",
                IsWalkable = false,
                IsTransparent = false,
                Type = TerrainType.WoodWall
            },
        };
    }
}
