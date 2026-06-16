using System;

namespace AlgorytmyStrDan.Algorytmy
{
    internal static class MonteCarlo
    {
        private static Random losowanie = new Random();

        public static void Uruchom()
        {
            Console.WriteLine("Całkowanie metodą Monte Carlo");
            Console.WriteLine("Funkcja: f(x) = x^2");
            Console.WriteLine();

            Console.Write("Podaj początek przedziału: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Podaj koniec przedziału: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Podaj liczbę losowań: ");
            int liczbaLosowan = int.Parse(Console.ReadLine());

            if (a >= b || liczbaLosowan <= 0)
            {
                Console.WriteLine("Podano nieprawidłowe dane.");
                return;
            }

            double wynik = ObliczCalke(a, b, liczbaLosowan);

            Console.WriteLine();
            Console.WriteLine($"Przybliżona wartość całki wynosi: {wynik}");
        }

        private static double Funkcja(double x)
        {
            return x * x;
        }

        private static double ObliczCalke(double a, double b, int liczbaLosowan)
        {
            double suma = 0;

            for (int i = 0; i < liczbaLosowan; i++)
            {
                double x = a + losowanie.NextDouble() * (b - a);
                suma += Funkcja(x);
            }

            return (b - a) * suma / liczbaLosowan;
        }
    }
}