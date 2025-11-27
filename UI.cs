using MyDictionaryApp;
using System.Collections.Generic;

namespace MyDictionaryApp
{
    public static class UI
    {
        public static void Title(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("======== " + text + " ========");
            Console.ResetColor();
        }

        public static void Success(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(text);
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void Error(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void Info(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(text);
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void MenuOption(string key, string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{key}. ");
            Console.ResetColor();
            Console.WriteLine(text);
        }

        public static string PromptInput(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(message);
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Gray;
            string input = Console.ReadLine();
            Console.ResetColor();

            Console.WriteLine();
            return input;
        }

        public static void Separator()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("------------------------------");
            Console.ResetColor();
        }

        public static void CleanScreen()
        {
            Console.Clear();
        }
    }
}