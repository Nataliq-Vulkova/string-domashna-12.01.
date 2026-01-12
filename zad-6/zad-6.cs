using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace zad_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Въведи низ с главни латински букви: ");
            string niz = Console.ReadLine();
            bool vsRazlichni = true;
            for (int i = 0; i < niz.Length; i++)
            {
                char c = niz[i];

                if (niz.IndexOf(c) != niz.LastIndexOf(c))
                {
                    vsRazlichni = false;
                    break;
                }
            }
            if (vsRazlichni)
            {
                Console.WriteLine("Всички букви са различни.");
            }
            else
            {
                Console.WriteLine("Някои букви се повтарят.");
            }
        }
    }
}
