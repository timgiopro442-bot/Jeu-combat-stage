using System;
using System.Collections.Generic;
using System.Text;

namespace Combat
{
    public static class ConsoleUtilitaire
    {
        public static void PrintWithColor(string text="", ConsoleColor consoleColor = ConsoleColor.White)
        {
            Console.ForegroundColor = consoleColor;
            Console.Write(text);
          


        }
        public static void PrintWithReturnWhite(string text = "", ConsoleColor consoleColor = ConsoleColor.White)
        {
            PrintWithColor(text, consoleColor);
            Console.ForegroundColor = ConsoleColor.White;
        }

        public static void ChangeColor(ConsoleColor consoleColor = ConsoleColor.White)
        {
            Console.ForegroundColor = consoleColor;
        }
    }
}
