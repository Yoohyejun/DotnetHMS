using HospitalManagementSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalManagementSystem.Utils
{
    public static class ConsoleHelpers
    {
        public static string ReadPasswordMasked(string? prompt = null, char mask = '*')
        {
            if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);

            var buf = new Stack<char>();
            ConsoleKeyInfo k;

            while ((k = Console.ReadKey(intercept: true)).Key != ConsoleKey.Enter)
            {
                if (k.Key == ConsoleKey.Backspace && buf.Count > 0)
                {
                    Console.Write("\b \b");
                    buf.Pop();
                }
                else if (!char.IsControl(k.KeyChar))
                {
                    buf.Push(k.KeyChar);
                    Console.Write(mask);
                }
            }
            Console.WriteLine();
            return new string(buf.Reverse().ToArray());
        }

        public static void Pause(string? msg = null)
        {
            Console.WriteLine(string.IsNullOrWhiteSpace(msg) ? "--Press any key to return menu--": msg);
            Console.ReadKey(true);
        }

        public static void PrintOrEmpty<T>(IEnumerable<T> items, string emptyMsg, Func<T, string>? format = null)
        {
            var list = items?.ToList() ?? new List<T>();
            if (list.Count == 0)
            {
                Console.WriteLine(emptyMsg);
                return;
            }

            if (format is null)
                foreach (var x in list) Console.WriteLine(x);
            else
                foreach (var x in list) Console.WriteLine(format(x));
        }
    }
}
