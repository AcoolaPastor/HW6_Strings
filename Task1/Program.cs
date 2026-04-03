using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

//Ввести с клавиатуры предложение. Предложение представляет собой слова, разделенные пробелом. Знаки препинания не используются.
//Найти самое длинное слово в строке.
namespace HW6_Strings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str = Console.ReadLine();
            string[] strArray = str.Split();
            string max = "";

            foreach (string s in strArray)
            {
                if (s.Length > max.Length)
                    max = s;
            }
            Console.WriteLine(max);
            Console.ReadKey();
        }
    }
}
