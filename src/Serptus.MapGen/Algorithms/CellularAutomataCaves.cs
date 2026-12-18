using Serptus.Core.Terrain;
using Serptus.MapGen.Utilities;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Serptus.MapGen.Algorithms
{
    internal class CellularAutomataCaves
    {
        MapSettings Settings;

        public CellularAutomataCaves(MapSettings settings)
        {
            Settings = settings;
        }

        public List<TerrainType> Generate()
        {
            Random rng = new Random(Settings.Seed);

            byte[] map = RandomFill(rng, 45);
            int survivalLimit = 4;
            int birthLimit = 5;

            for (int i = 0; i < 5; i++)
            {
                map = Step(map, survivalLimit, birthLimit);
            }

            List<TerrainType> typeMap = Convert(map, TerrainType.CaveWall, TerrainType.CaveFloor);

            return typeMap;
        }

        private byte[] Step(byte[] current, int survivalLimit, int birthLimit)
        {
            byte[] next = new byte[Settings.Width * Settings.Height];
            byte wall = 1;
            byte floor = 0;

            for (int y = 0; y < Settings.Height; y++)
            {
                for (int x = 0; x < Settings.Width; x++)
                {
                    int index = (y * Settings.Width) + x;
                    int neighbourWalls = GridNeighbours.CountNeighbours(current, Settings, x, y);

                    if (current[index] == wall)
                    {
                        next[index] = neighbourWalls >= survivalLimit ? wall : floor;
                    }
                    else
                    {
                        next[index] = neighbourWalls >= birthLimit ? wall : floor;
                    }
                }
            }

            return next;
        }

        private byte[] RandomFill(Random rng, int percentFill)
        {
            byte wall = 1;
            byte floor = 0;
            byte[] map = new byte[Settings.Width * Settings.Height];

            for (int y = 0; y < Settings.Height; y++)
            {
                for (int x = 0; x < Settings.Width; x++)
                {
                    bool isBorder = x >= Settings.Width || x < 0 || y >= Settings.Height || y < 0;
                    int index = (y * Settings.Width) + x;

                    if (isBorder)
                    {
                        map[index] = wall;
                    }
                    else if (rng.Next(100) < percentFill)
                    {
                        map[index] = wall;
                    }
                    else
                    {
                        map[index] = floor;
                    }
                }
            }

            return map;
        }

        private List<TerrainType> Convert(byte[] map, TerrainType wall, TerrainType floor)
        {
            return map.Select(cell => cell == (byte)1 ? wall : floor).ToList();
        }
    }
}
