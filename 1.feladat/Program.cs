using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
            int[] szamok = new int[10];
            Random random = new Random();
           int paros = 0;
           int paratlan = 0;

            Console.WriteLine("A tömb elemei:");
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = random.Next(1,101);
                Console.Write(szamok[i] +" ");

                if (szamok[i] % 2 == 0)
                {
                    paros++;
                }
                if (szamok[i] % 2 != 0)
                {
                    paratlan++;
                }
            }
            Console.WriteLine("");
            Console.Write($"Páros számok száma: {paros}");
            Console.Write($"Páratlan számok száma: {paratlan}");
        }
    }
}
