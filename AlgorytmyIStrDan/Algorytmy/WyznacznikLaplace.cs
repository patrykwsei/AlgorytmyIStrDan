using System;

namespace AlgorytmyStrDan.Algorytmy
{
    internal static class WyznacznikLaplace
    {
        public static void Uruchom()
        {
            Console.WriteLine("Algorytm obliczania wyznacznika macierzy - rozwinięcie Laplace'a");
            Console.WriteLine();

            Console.Write("Podaj rozmiar macierzy n: ");
            int n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Rozmiar macierzy musi być większy od zera.");
                return;
            }

            double[,] macierz = new double[n, n];

            Console.WriteLine();
            Console.WriteLine("Podaj elementy macierzy:");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    macierz[i, j] = double.Parse(Console.ReadLine());
                }
            }

            double wynik = ObliczWyznacznik(macierz);

            Console.WriteLine();
            Console.WriteLine($"Wyznacznik macierzy wynosi: {wynik}");
        }

        private static double ObliczWyznacznik(double[,] macierz)
        {
            int n = macierz.GetLength(0);

            if (n == 1)
            {
                return macierz[0, 0];
            }

            if (n == 2)
            {
                return macierz[0, 0] * macierz[1, 1] - macierz[0, 1] * macierz[1, 0];
            }

            double wynik = 0;

            for (int kolumna = 0; kolumna < n; kolumna++)
            {
                double znak = kolumna % 2 == 0 ? 1 : -1;
                double[,] minor = PobierzMinor(macierz, 0, kolumna);

                wynik += znak * macierz[0, kolumna] * ObliczWyznacznik(minor);
            }

            return wynik;
        }

        private static double[,] PobierzMinor(double[,] macierz, int pominWiersz, int pominKolumne)
        {
            int n = macierz.GetLength(0);
            double[,] minor = new double[n - 1, n - 1];

            int nowyWiersz = 0;

            for (int i = 0; i < n; i++)
            {
                if (i == pominWiersz)
                {
                    continue;
                }

                int nowaKolumna = 0;

                for (int j = 0; j < n; j++)
                {
                    if (j == pominKolumne)
                    {
                        continue;
                    }

                    minor[nowyWiersz, nowaKolumna] = macierz[i, j];
                    nowaKolumna++;
                }

                nowyWiersz++;
            }

            return minor;
        }
    }
}