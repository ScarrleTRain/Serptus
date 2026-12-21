using Serptus.Core.Terrain;

namespace Serptus.MapGen.Algorithms
{
    internal class CellularAutomataCaves
    {
        private MapSettings Settings;
        private const byte Wall = 1;
        private const byte Floor = 0;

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

            RemoveSmallRegions(map, 6, 25);
            List<List<int>> regions = MapValidation.FindRegions(map, Settings, Floor);
            ConnectRegions(map, regions);

            List<TerrainType> typeMap = Convert(map, TerrainType.CaveWall, TerrainType.CaveFloor);

            return typeMap;
        }

        private byte[] Step(byte[] current, int survivalLimit, int birthLimit)
        {
            byte[] next = new byte[Settings.Size];

            for (int y = 0; y < Settings.Height; y++)
            {
                for (int x = 0; x < Settings.Width; x++)
                {
                    int index = (y * Settings.Width) + x;
                    int neighbourWalls = Utilities.CountNeighbours(current, Settings, x, y);

                    if (current[index] == Wall)
                    {
                        next[index] = neighbourWalls >= survivalLimit ? Wall : Floor;
                    }
                    else
                    {
                        next[index] = neighbourWalls >= birthLimit ? Wall : Floor;
                    }
                }
            }

            return next;
        }

        private int ConnectRegions(byte[] map, List<List<int>> regions, int radius = 1)
        {
            if (regions.Count <= 1)
                return 0;

            int tunnels = 0;

            List <List<int>> edges = regions.Select(region => region.Where(cell => IsRegionEdge(map, cell)).ToList()).ToList();
            List<int> order = Enumerable.Range(0, regions.Count).OrderByDescending(i => regions[i].Count).ToList();
            List<int> connected = [order[0]];
            List<int> pending = order.Skip(1).ToList();

            while (pending.Count > 0)
            {
                int bestDistance = -1, bestStart = 0, bestEnd = 0, bestPendingRegion = 0;
                // start is an edge cell of a pending room, and end is an edge cell of a connected room.
                for (int pendingRegion = 0; pendingRegion < pending.Count; pendingRegion++)
                {
                    foreach(int start in edges[pending[pendingRegion]])
                    {
                        foreach(int connectedRegion in connected)
                        {
                            foreach(int end in edges[connectedRegion])
                            {
                                int d = Utilities.DistanceSquared(start, end, Settings.Width);
                                if (bestDistance < 0 || d < bestDistance)
                                {
                                    bestDistance = d;
                                    bestStart = start;
                                    bestEnd = end;
                                    bestPendingRegion = pendingRegion;
                                }
                            }
                        }
                    }
                }

                CarveTunnel(map, bestStart, bestEnd, radius);
                connected.Add(pending[bestPendingRegion]);
                pending.RemoveAt(bestPendingRegion);
                tunnels++;
            }

            return tunnels;
        }

        private void CarveTunnel(byte[] map, int start, int end, int radius)
        {
            int startX = start % Settings.Width;
            int startY = start / Settings.Width;
            int endX = end % Settings.Width;
            int endY = end / Settings.Width;
            int dx = Math.Abs(endX - startX);
            int dy = -Math.Abs(endY - startY);
            int sx = startX < endX ? 1 : -1;
            int sy = startY < endY ? 1 : -1;
            int err = dx + dy;

            while (true)
            {
                CarveCircle(map, startX, startY, radius);

                if (startX == endX && startY == endY) break;

                int e2 = 2 * err;
                if (e2 >= dy)
                {
                    err += dy;
                    startX += sx;
                    CarveCircle(map, startX, startY, radius);
                }
                if (e2 <= dx)
                {
                    err += dx;
                    startY += sy;
                }
            }
        }

        private void CarveCircle(byte[] map, int centreX, int centreY, int radius)
        {
            for (int y = centreY - radius; y <= centreY + radius; y++)
            {
                for (int x = centreX - radius; x <= centreX + radius; x++)
                {
                    bool insideMap = x > 0 && y > 0 && x < Settings.Width - 1 && y < Settings.Height - 1;
                    bool insideCircle = ((x - centreX) * (x - centreX)) + ((y - centreY) * (y - centreY)) <= radius * radius;
                    if (insideMap && insideCircle)
                    {
                        map[(y * Settings.Width) + x] = Floor;
                    }
                }
            }
        }

        private void RemoveSmallRegions(byte[] map, int minWallSize, int minRegionSize)
        {
            foreach(List<int> region in MapValidation.FindRegions(map, Settings, Wall))
            {
                if (region.Count < minWallSize)
                {
                    foreach(int cell in region)
                    {
                        map[cell] = Floor;
                    }
                }
            }

            foreach (List<int> region in MapValidation.FindRegions(map, Settings, Floor))
            {
                if (region.Count < minRegionSize)
                {
                    foreach (int cell in region) map[cell] = Wall;
                }
            }
        }

        private bool IsRegionEdge(byte[] map, int cell)
        {
            return map[cell - 1] == Wall 
                || map[cell + 1] == Wall 
                || map[cell - Settings.Width] == Wall 
                || map[cell + Settings.Width] == Wall;
        }

        private byte[] RandomFill(Random rng, int percentFill)
        {
            byte[] map = new byte[Settings.Size];

            for (int y = 0; y < Settings.Height; y++)
            {
                for (int x = 0; x < Settings.Width; x++)
                {
                    bool isBorder = x == Settings.Width - 1 || x == 0 || y >= Settings.Height - 1 || y == 0;
                    int index = (y * Settings.Width) + x;

                    if (isBorder)
                    {
                        map[index] = Wall;
                    }
                    else if (rng.Next(100) < percentFill)
                    {
                        map[index] = Wall;
                    }
                    else
                    {
                        map[index] = Floor;
                    }
                }
            }

            return map;
        }

        private List<TerrainType> Convert(byte[] map, TerrainType wall, TerrainType floor)
        {
            return map.Select(cell => cell == 1 ? wall : floor).ToList();
        }
    }
}
