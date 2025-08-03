using System;

namespace PB.MapFolder
{
    internal class MapBox : MapElement
    {
        public MapBox(int x, int y, char avatar) : base(x, y, avatar)
        {
            PosX = x; PosY = y; Avatar = avatar;
        }
    }
}
