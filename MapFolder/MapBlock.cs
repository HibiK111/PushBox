using System;

namespace PB.MapFolder
{
    internal class MapBlock : MapElement
    {
        public MapBlock(int x, int y, char avatar) : base(x, y, avatar)
        {
            PosX = x; PosY = y; Avatar = avatar;
        }
    }
}
