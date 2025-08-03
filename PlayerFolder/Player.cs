using System;

namespace PB.PlayerFolder
{
    internal class Player
    {
        public Player(int x, int y, char avatar)
        {
            PosX = x; PosY = y; Avatar = avatar;
        }
        public int PosX { get; set; }
        public int PosY { get; set; }
        public char Avatar { get; set; }
    }
}