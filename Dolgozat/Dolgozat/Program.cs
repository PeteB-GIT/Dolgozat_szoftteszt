using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dolgozat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int S = 0;
            int M = 0;
            int L = 0;


            while (true)
            {
                Console.Write("Írd be a csomag súlyát: ");
                double Csomagsuly = double.Parse(Console.ReadLine());
                if (Csomagsuly > 0 || Csomagsuly >= 5)
                {
                    S += 1;
                }
                else if (Csomagsuly > 5 || Csomagsuly >= 15)
                {
                    M += 1;
                }
                else if (Csomagsuly > 15 || Csomagsuly >= 30)
                {
                    L += 1;
                }
                else if (Csomagsuly > 30)
                {
                    Console.WriteLine();
                }
                else if (Csomagsuly == 0)
                {
                    Console.WriteLine($"S: {S} db\nM: {M}db\nL: {L} db");
                    break;
                }


            }
        }
    }
}
