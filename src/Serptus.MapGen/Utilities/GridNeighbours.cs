using Serptus.Core.Terrain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.MapGen.Utilities
{
    internal class GridNeighbours
    {
        public static int CountNeighbours(List<TerrainType> map, MapSettings settings, int x, int y, bool typeSpecific = false)
        {
            int count = 0;
            TerrainType currentCell = map[(y * settings.Width) + x];

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dy == 0 && dx == 0)
                        continue;

                    int neighbourX = x + dx;
                    int neighbourY = y + dy;

                    if (neighbourX >= settings.Width || neighbourX < 0 || neighbourY >= settings.Height || neighbourY < 0)
                    {
                        // count++; For CellularAutomata, if enum is ?? Check.
                        continue;
                    }

                    TerrainType neighbor = map[(neighbourY * settings.Width) + neighbourX];

                    if (typeSpecific && neighbor != currentCell)
                        continue;

                    count++;
                }
            }

            return count;
        }

        public static int CountNeighbours(byte[] map, MapSettings settings, int x, int y)
        {
            int count = 0;
            byte currentCell = map[(y * settings.Width) + x];

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dy == 0 && dx == 0)
                        continue;

                    int neighbourX = x + dx;
                    int neighbourY = y + dy;

                    if (neighbourX >= settings.Width || neighbourX < 0 || neighbourY >= settings.Height || neighbourY < 0)
                    {
                        count++;
                        continue;
                    }

                    byte neighbor = map[(neighbourY * settings.Width) + neighbourX];

                    if (neighbor == (byte)1)
                        count++;
                }
            }

            return count;
        }
    }
}
