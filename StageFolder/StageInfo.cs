namespace PB.StageFolder
{
    internal class StageInfo
    {
        public string Name { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int BoxCount { get; set; }
        public int TargetCount { get; set; }
        public int[,] Elements { get; set; }
        public int PlayerX { get; set; }
        public int PlayerY { get; set; }
        public char Avatar { get; set; }
    }
}