using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Ввести с клавиатуры предложение. Предложение представляет собой слова, разделенные пробелом. Знаки препинания не используются.
//Составить программу, определяющую является ли строка палиндромом без учёта пробелов и регистра (пример палиндрома – «А роза упала на лапу Азора»).
namespace Less2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str = Console.ReadLine();
            str = str.Replace(" ","").ToLower();

            //Console.WriteLine(str);
            int left = 0;
            int right = str.Length - 1;

            bool isPalindrom = true;

            while (left < right)
            {
                if (str[left] != str[right])
                {
                    isPalindrom = false;
                    break;
                }
                left++;
                right--;
            }
            Console.WriteLine(isPalindrom ? "Это палиндром" : "Это не палиндром");
            Console.ReadKey();
        }
    }
}
