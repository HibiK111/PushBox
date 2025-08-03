using PB.MapFolder;
using PB.PlayerFolder;

namespace PB
{
    internal class Renderer
    {
        public Renderer() { }
        public void Render()
        {
            GameMap map = MapController.Instance.CurrentMap;
            Player player = PlayerController.Instance.CurrentPlayer;
            int height = map.Height;
            int width = map.Width;
            var staticElements = map.StaticElements;
            var boxElements = map.BoxElements;
            var targetElements = map.TargetElements;

            for(int y = 0; y < height; y++)
            {
                for(int x = 0; x < width; x++)
                {
                    APITools.Draw(staticElements[y, x].PosX,
                        staticElements[y, x].PosY, staticElements[y, x].Avatar);
                }
            }
            foreach (var target in targetElements)
            {
                APITools.Draw(target.PosX, target.PosY, target.Avatar);
            }
            foreach(var box in boxElements)
            {
                APITools.Draw(box.PosX, box.PosY, box.Avatar);
            }
            APITools.Draw(player.PosX, player.PosY, player.Avatar);
        }
    }
}
