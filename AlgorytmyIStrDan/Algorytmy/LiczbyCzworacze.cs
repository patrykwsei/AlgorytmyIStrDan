using System;

namespace AlgorytmyStrDan.Algorytmy
{
    internal static class LiczbyCzworacze
    {
        public static void Uruchom()
        {
            Console.WriteLine("Algorytm poszukiwania liczb czworaczych");
            Console.WriteLine("Liczby czworacze mają postać: p, p + 2, p + 6, p + 8");
            Console.WriteLine();

            Console.Write("Podaj górny zakres: ");
            int limit = int.Parse(Console.ReadLine());

            if (limit < 2)
            {
                Console.WriteLine("Zakres musi być większy lub równy 2.");
                return;
            }

            bool[] pierwsze = SitoEratostenesa(limit + 8);

            bool znaleziono = false;

            Console.WriteLine();
            Console.WriteLine("Znalezione liczby czworacze:");

            for (int p = 2; p + 8 <= limit; p++)
            {
                if (pierwsze[p] && pierwsze[p + 2] && pierwsze[p + 6] && pierwsze[p + 8])
                {
                    Console.WriteLine($"{p}, {p + 2}, {p + 6}, {p + 8}");
                    znaleziono = true;
                }
            }

            if (!znaleziono)
            {
                Console.WriteLine("Nie znaleziono liczb czworaczych w podanym zakresie.");
            }
        }

        private static bool[] SitoEratostenesa(int n)
        {
            bool[] pierwsze = new bool[n + 1];

            for (int i = 2; i <= n; i++)
            {
                pierwsze[i] = true;
            }

            for (int i = 2; i * i <= n; i++)
            {
                if (pierwsze[i])
                {
                    for (int j = i * i; j <= n; j += i)
                    {
                        pierwsze[j] = false;
                    }
                }
            }

            return pierwsze;
        }
    }
}