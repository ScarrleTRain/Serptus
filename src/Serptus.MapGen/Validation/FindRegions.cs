using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.MapGen
{
    public partial class MapValidation
    {
        public static List<List<int>> FindRegions(byte[] map, MapSettings settings, byte targetTile)
        {
            bool[] visited = new bool[settings.Size];
            List<List<int>> regions = new();

            for (int i = 0; i < settings.Size; i++)
            {
                if (visited[i] || map[i] != targetTile)
                    continue;

                List<int> region = [i];
                visited[i] = true;

                int head = 0;
                while (head < region.Count)
                {
                    int cell = region[head];
                    int x = cell % settings.Width;
                    int y = cell / settings.Width;

                    int[] neighbours =
                    {
                        x > 0 ? cell - 1 : -1,
                        x < settings.Width - 1 ? cell + 1 : -1,
                        y > 0 ? cell - settings.Width : -1,
                        y < settings.Height - 1 ? cell + settings.Width : -1
                    };

                    foreach (int n in neighbours)
                    {
                        if (n >= 0 && !visited[n] && map[n] == targetTile)
                        {
                            visited[n] = true;
                            region.Add(n);
                        }
                    }

                    head++;
                }

                regions.Add(region);
            }

            return regions;
        }
    }
}
