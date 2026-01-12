using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_7
{
    internal class Program
    {
        static int BroiSreshtaniq(string S1, string S2)
        {
            int count = 0;
            int index = 0;
            while ((index = S1.IndexOf(S2, index)) != -1)
            {
                count++;
                index += S2.Length;
            }
            return count;
        }
        static void Main(string[] args)
        {
            Console.Write("Въведи низ №1: ");
            string S1 = Console.ReadLine();
            Console.Write("Въведи низ №2: ");
            string S2 = Console.ReadLine();
            int rezult = BroiSreshtaniq(S1, S2);
            Console.WriteLine($"Символният низ S2 се съдържа {rezult} пъти в S1.");
        }
    }
}
