namespace PB.MapFolder
{
    internal class MapController
    {
        static public MapController instance = new MapController();
        static public MapController Instance { get { return instance; } }
        private MapController() { }
        public GameMap CurrentMap { get; set; }
        public bool CheckMove(Input input, int x, int y)
        {
            if (CurrentMap.StaticElements[y, x] is MapBlock)
            {
                return false;
            }
            for (int i = 0; i < CurrentMap.BoxElements.Length; i++)
            {
                if (CurrentMap.BoxElements[i].PosX == x && CurrentMap.BoxElements[i].PosY == y)
                {
                    var box = CurrentMap.BoxElements[i];
                    int resetX = box.PosX; int resetY = box.PosY;
                    switch (input)
                    {
                        case Input.Up: box.PosY--; break;
                        case Input.Down: box.PosY++; break;
                        case Input.Left: box.PosX--; break;
                        case Input.Right: box.PosX++; break;
                    }
                    if (CurrentMap.StaticElements[box.PosY, box.PosX] is MapBlock)
                    {
                        box.PosX = resetX; box.PosY = resetY;
                        return false;
                    }
                    foreach (var eBox in CurrentMap.BoxElements)
                    {
                        if (eBox != box)
                        {
                            if (eBox.PosX == box.PosX && eBox.PosY == box.PosY)
                            {
                                box.PosX = resetX; box.PosY = resetY;
                                return false;
                            }
                        }
                    }
                }
            }
            return true;
        }
    }
}
