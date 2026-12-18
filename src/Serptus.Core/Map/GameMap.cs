using Serptus.Core.Terrain;
using System.Net.NetworkInformation;

namespace Serptus.Core.Map
{
    public class GameMap
    {
        public int Width { get; set; }
        public int Height { get; set; }
        private Tile[] TileMap { get; set; }
        private int Length => Width * Height;

        public GameMap(int width, int height)
        {
            Width = width;
            Height = height;
            TileMap = new Tile[Length];
        }

        public GameMap(int width, int height, List<TerrainType> inputMap)
        {
            Width = width;
            Height = height;
            TileMap = inputMap.Select(tt => new Tile(tt)).ToArray();
        }

        /// <summary>
        /// Get Tile as a multi-dimensional array.
        /// </summary>
        /// <param name="x">X-index of Tile (left-to-right).</param>
        /// <param name="y">Y-index of Tile (top-to-bottom).</param>
        /// <returns>THE TILE RRRR</returns>
        public Tile GetTile(int x, int y)
        {
            return TileMap[(y * Width) + x];
        }

        /// <summary>
        /// Get Tile as a single dimensional array.
        /// </summary>
        /// <param name="i">Single dimensional Tile index.</param>
        /// <returns>THE TILE RRRR</returns>
        public Tile GetTile(int i)
        {
            return TileMap[i];
        }

        /// <summary>
        /// Set Tile as a multi-dimensional array.
        /// </summary>
        /// <param name="x">X-index of Tile (left-to-right).</param>
        /// <param name="y">Y-index of Tile (top-to-bottom).</param>
        /// <param name="tile">Tile to set</param>
        public void SetTile(int x, int y, Tile tile)
        {
            TileMap[(y * Width) + x] = tile;
        }

        /// <summary>
        /// Set Tile as a single dimensional array.
        /// </summary>
        /// <param name="i">Single dimensional Tile index.</param>
        /// <param name="tile">Tile to set</param>
        public void SetTile(int i, Tile tile)
        {
            TileMap[i] = tile;
        }

        public void TestMapInit()
        {
            int numberOfTerrainTypes = Enum.GetNames<TerrainType>().Length;
            for (int i = 0; i < Length; i++)
            {
                int randomTerrainType = Random.Shared.Next(numberOfTerrainTypes);
                SetTile(i, new Tile(randomTerrainType));
            }
        }

        public void TestMapInit2()
        {
            int numberOfTerrainTypes = Enum.GetNames<TerrainType>().Length;
            for (int i = 0; i < Length; i++)
            {
                int randomTerrainType = Random.Shared.Next(100) <= 20 ? 1 : 0;
                SetTile(i, new Tile(randomTerrainType));
            }
        }

        public void TestMapInit3()
        {
            int numberOfTerrainTypes = Enum.GetNames<TerrainType>().Length;
            for (int i = 0; i < Length; i++)
            {
                int randomTerrainType = Random.Shared.Next(10) <= 2 ? (Random.Shared.Next(2) * 2) + 1 : Random.Shared.Next(2) * 2;
                SetTile(i, new Tile(randomTerrainType));
            }
        }
    }
}
