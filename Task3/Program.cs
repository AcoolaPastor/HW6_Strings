using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Дана строка S. Из строки требуется удалить текст, заключенный в фигурные скобки. В строке может быть несколько фрагментов, заключённых в фигурные скобки.
//Возможно использование вложенных фигурных скобок, необходимо, чтобы программа это учитывала.
namespace Less3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str = Console.ReadLine();
            StringBuilder sb = new StringBuilder();

            int level = 0;

            foreach (char c in str)
            {
                if (c == '{')
                {
                    level++;
                    continue;
                }
                if (c == '}')
                {
                    level --;
                    continue;
                }
                if (level == 0)
                {
                    sb.Append(c);
                }
            }
            Console.WriteLine(sb.ToString());
            Console.ReadKey();
        }
    }
}
