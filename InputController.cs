using System;

namespace PB
{
    enum Input
    {
        Up,
        Down,
        Left,
        Right,
        Enter,
        None,
    }
    static class InputController
    {
        static public Input GetInput()
        {
            Input input = Input.None;
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.W: input = Input.Up; break;
                case ConsoleKey.S: input = Input.Down; break;
                case ConsoleKey.A: input = Input.Left; break;
                case ConsoleKey.D: input = Input.Right; break;
                case ConsoleKey.Enter: input = Input.Enter; break;
                default: break;
            }
            return input;
        }
    }
}
