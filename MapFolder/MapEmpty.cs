using System;

namespace PB.MapFolder
{
    internal class MapEmpty : MapElement
    {
        public MapEmpty(int x, int y, char avatar) : base(x, y, avatar)
        {
            PosX = x; PosY = y; Avatar = avatar;
        }
    }
}
