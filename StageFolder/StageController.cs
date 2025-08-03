using Newtonsoft.Json;
using PB.MapFolder;
using PB.PlayerFolder;
using System;
using System.IO;

namespace PB.StageFolder
{
    internal class StageController
    {
        static private StageController instance = new StageController();
        static public StageController Instance { get { return instance; } }
        private StageController() { }

        public StageInfo[] stageInfos = null;

        public void GetConfigure(string path)
        {
            string stageJson = File.ReadAllText(path);
            stageInfos = JsonConvert.DeserializeObject<StageInfo[]>(stageJson);
        }
        public void SelectionIF()
        {
            Console.Clear();
            Console.CursorVisible = true;
            Console.WriteLine("************推箱子************");
            for (int i = 0; i < stageInfos.Length; i++)
            {
                Console.WriteLine($"{i+1} " + stageInfos[i].Name);
            }
            Console.WriteLine("0 退出游戏");
            Console.CursorTop = 1;
            int selection = 0; bool selectOver = false;
            while (true)
            {
                Input input = InputController.GetInput();
                switch (input)
                {
                    case Input.Up:  {
                                        if (selection > 0)
                                        {
                                            selection--;
                                            Console.CursorTop--;
                                        } break;
                                    }
                    case Input.Down:{
                                        if (selection < stageInfos.Length)
                                        {
                                            selection++;
                                            Console.CursorTop++;
                                        } break;
                                    }
                    case Input.Enter: selectOver = true; break;
                    default: break;
                }
                if (selectOver) break;
            }
            Console.Clear();
            SelectLevel(selection);
            Console.CursorVisible = false;
        }
        public bool SelectLevel(int id)
        {
            if (id >= stageInfos.Length)
            {
                Environment.Exit(0);
                return false;
            }
            StageInfo stageInfo = stageInfos[id];

            Player player = new Player(stageInfo.PlayerX, stageInfo.PlayerY,
                                                            stageInfo.Avatar);
            PlayerController.Instance.CurrentPlayer = player;

            int[,] mapInfo = stageInfo.Elements;
            GameMap map = new GameMap();
            MapController.Instance.CurrentMap = map;
            map.Width = stageInfo.Width;
            map.Height = stageInfo.Height;
            map.BoxCount = stageInfo.BoxCount;
            map.TargetCount = stageInfo.TargetCount;
            map.StaticElements = new MapElement[map.Width, map.Height];
            map.BoxElements = new MapElement[map.BoxCount];
            map.TargetElements = new MapElement[map.TargetCount];

            map.InitMap(mapInfo, map.Height, map.Width);

            return true;
        }
        public bool CheckClear()
        {
            GameMap map = MapController.Instance.CurrentMap;
            bool flag = false;
            var boxElements = map.BoxElements;
            var targetElements = map.TargetElements;
            foreach (var target in targetElements)
            {
                flag = false;
                foreach (var box in boxElements)
                {
                    if (target.PosX == box.PosX && target.PosY == box.PosY)
                    { flag = true; break; }
                }
                if (!flag) return false;
            }
            return true;
        }
    }
}
