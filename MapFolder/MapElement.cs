using System;

namespace PB.MapFolder
{
    abstract class MapElement
    {
        public MapElement(int x, int y, char avatar)
        {
            PosX = x; PosY = y; Avatar = avatar;
        }
        public int PosX { get; set; }
        public int PosY { get; set; }
        public char Avatar { get; set; }
    }
}