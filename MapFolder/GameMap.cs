using System;

namespace PB.MapFolder
{
    internal class GameMap
    {
        public GameMap() { }
        public void InitMap(int[,]mapInfo, int Height, int Width)
        {
            int box = 0; int target = 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    switch (mapInfo[y, x])
                    {
                        case 0: StaticElements[y, x] = new MapEmpty(x, y, ' '); break;
                        case 1: StaticElements[y, x] = new MapBlock(x, y, '#'); break;
                        case 2:
                            {
                                StaticElements[y, x] = new MapEmpty(x, y, ' ');
                                BoxElements[box] = new MapBox(x, y, '@');
                                box++; break;
                            }
                        case 3:
                            {
                                StaticElements[y, x] = new MapEmpty(x, y, ' ');
                                TargetElements[target] = new MapTarget(x, y, 'A');
                                target++; break;
                            }
                        default: break;
                    }
                }
            }
        }
        public int Width { get; set; }
        public int Height { get; set; }
        public int BoxCount {  get; set; }
        public int TargetCount { get; set; }
        public MapElement[,] StaticElements { get; set; }
        public MapElement[] BoxElements { get; set; }
        public MapElement[] TargetElements { get; set; }
    }
}
