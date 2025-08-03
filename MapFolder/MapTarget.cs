using System;

namespace PB.MapFolder
{
    internal class MapTarget : MapElement
    {
        public MapTarget(int x, int y, char avatar) : base(x, y, avatar)
        {
            PosX = x; PosY = y; Avatar = avatar;
        }
    }
}
