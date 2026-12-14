namespace Serptus.Core.Map
{
    public class Map
    {
        public required int Width { get; set; }
        public required int Height { get; set; }
        private Tile[] TileMap { get; set; }

        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            TileMap = new Tile[width * height];
        }

        public Tile GetTile(int x, int y)
        {
            return TileMap[(y * Width) + x];
        }

        public void SetTile(int x, int y, Tile tile)
        {
            TileMap[(y * Width) + x] = tile;
        }
    }
}
