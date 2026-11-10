using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            int skaits = 0;
            int summa = 0;
                int pozitivi = 0;
                int negativi = 0;
            int lielakais = int. MinValue;

            while(true)
            {
                Console.WriteLine("ievadīt veselu skaitli,");
                if (int.TryParse(Console.ReadLine(), out int skaitlis));
                if (skaitlis == 0)
                {
                    break;
                }
                skaits++;
                summa += skaitlis;
                if (skaitlis > 0)
                {
                    pozitivi++;
                }
                else
                {
                    negativi++;
                }
                if (skaitlis > lielakais)
                {
                    lielakais = skaitlis;
                }
            }
           if (skaits == 0)
            {
                Console.WriteLine("Ņav ievadīts neviens skaitlis");
            }
            else
            {
                double videjais = (double)summa / skaits;
                Console.WriteLine($"skaits: " + skaits + " summa" + summa + " videjais" + Math.Round(videjais, 2) + " pozitīvi" + pozitivi + " negatīvi: " + negativi + " lielākais " + lielakais);
            }
        }
    }
}
