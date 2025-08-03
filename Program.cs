using PB.MapFolder;
using PB.PlayerFolder;
using PB.StageFolder;
using System;
using Newtonsoft.Json;

namespace PB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StageController.Instance.GetConfigure("stageinfo.json");
            StageController.Instance.SelectionIF();
            Renderer renderer = new Renderer();
            Console.CursorVisible = false;
            while (true)
            {
                renderer.Render();
                Input input = InputController.GetInput();
                PlayerController.Instance.Move(input);
                if(StageController.Instance.CheckClear())
                {
                    Console.Clear();
                    Console.WriteLine("恭喜过关，请按任意键继续。。。");
                    Console.ReadKey(true);
                    StageController.Instance.SelectionIF();
                }
            }
        }
    }
}
