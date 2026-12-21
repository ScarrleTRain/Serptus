using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.MapGen
{
    public class MapSettings
    {
        public MapSettings(int width, int height, int seed)
        {
            Width = width;
            Height = height;
            Seed = seed;
        }

        //TODO: Add validation for size and stuff

        public int Width { get; init; }
        public int Height { get; init; }
        public int Seed { get; init; }
        public int Size => Width * Height;
    }
}
