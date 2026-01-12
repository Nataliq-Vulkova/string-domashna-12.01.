using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---Въведи дума---");
            string word = Console.ReadLine();
            if (string.IsNullOrEmpty(word))
            {
                return;
            }
            string code = word.Substring(0, 1);
            for (int i = 1; i < word.Length; i++)
            {
                string promenliva = code;
                code = promenliva + word[i] + promenliva;
            }
            Console.WriteLine("---Кодирана дума---");
            Console.WriteLine(code);
        }
    }
}
