using System;

namespace PB
{
    static class APITools
    {
        static public void Draw(int x, int y, char avatar)
        {
            Console.CursorLeft = x; Console.CursorTop = y;
            Console.WriteLine(avatar);
        }
    }
}