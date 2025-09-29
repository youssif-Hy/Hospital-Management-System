using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Hospital_Management_System.UI___Validatetion
{
    internal class UI
    {
        string CenterText(string text)
        {
            int padding = (Console.WindowWidth - text.Length) / 2;
            return new string(' ', Math.Max(padding, 0)) + text;
        }
        // دالة كتابة كلمة ببطء
        static void writeSlow(string word, int delay, int xaxis, int yaxis)
        {
            for (int i = 0; i < word.Length; i++)
            {
                Console.SetCursorPosition(xaxis + i, yaxis);
                Console.Write(word[i]);
                Thread.Sleep(delay);
            }
        }
        static void spas(string input, int xaise, int yaise)
        {
            for (int i = 0; i < input.Length; i++)
            {
                int positionX = xaise + i;
                if (positionX < Console.BufferWidth && yaise < Console.BufferHeight)
                {
                    Console.SetCursorPosition(positionX, yaise);
                    Console.Write(" ");
                }
            }
        }
    }
}
