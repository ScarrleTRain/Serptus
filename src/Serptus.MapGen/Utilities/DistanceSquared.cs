using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.MapGen
{
    public partial class Utilities
    {
        public static int DistanceSquared(int a, int b, int width)
        {
            int dx = (a % width) - (b % width);
            int dy = (a / width) - (b / width);
            return (dx * dx) + (dy * dy);
        }

        public static int DistanceSquared(int x1, int y1, int x2, int y2)
        {
            int dx = x1 - x2;
            int dy = y1 - y2;
            return (dx * dx) + (dy * dy);
        }
    }
}
