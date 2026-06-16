using System;
using System.Collections.Generic;

namespace AlgorytmyStrDan.Algorytmy
{
    internal static class MiejscaZerowe
    {
        public static void Uruchom()
        {
            Console.WriteLine("Poszukiwanie miejsc zerowych funkcji");
            Console.WriteLine("Funkcja: f(x) = x^3 - x - 2");
            Console.WriteLine();

            Console.Write("Podaj początek przedziału: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Podaj koniec przedziału: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Podaj krok przeglądu przedziału: ");
            double krok = double.Parse(Console.ReadLine());

            Console.Write("Podaj dokładność epsilon: ");
            double epsilon = double.Parse(Console.ReadLine());

            if (a >= b || krok <= 0 || epsilon <= 0)
            {
                Console.WriteLine("Podano nieprawidłowe dane.");
                return;
            }

            List<(double Lewy, double Prawy)> przedzialy = PrzegladPrzedzialu(a, b, krok);

            if (przedzialy.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("Nie znaleziono przedziałów, w których funkcja zmienia znak.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Znalezione przedziały oraz miejsca zerowe:");

            foreach (var przedzial in przedzialy)
            {
                double miejsceZerowe = Bisekcja(przedzial.Lewy, przedzial.Prawy, epsilon);

                Console.WriteLine($"Przedział: [{przedzial.Lewy}; {przedzial.Prawy}]");
                Console.WriteLine($"Miejsce zerowe: {miejsceZerowe}");
                Console.WriteLine();
            }
        }

        private static double Funkcja(double x)
        {
            return x * x * x - x - 2;
        }

        private static List<(double Lewy, double Prawy)> PrzegladPrzedzialu(double a, double b, double krok)
        {
            List<(double Lewy, double Prawy)> przedzialy = new List<(double Lewy, double Prawy)>();

            double x1 = a;
            double x2 = a + krok;

            while (x2 <= b)
            {
                double y1 = Funkcja(x1);
                double y2 = Funkcja(x2);

                if (y1 == 0)
                {
                    przedzialy.Add((x1, x1));
                }
                else if (y1 * y2 < 0)
                {
                    przedzialy.Add((x1, x2));
                }

                x1 = x2;
                x2 += krok;
            }

            return przedzialy;
        }

        private static double Bisekcja(double a, double b, double epsilon)
        {
            if (a == b)
            {
                return a;
            }

            double fa = Funkcja(a);
            double fb = Funkcja(b);

            if (fa == 0)
            {
                return a;
            }

            if (fb == 0)
            {
                return b;
            }

            if (fa * fb > 0)
            {
                throw new Exception("Funkcja nie zmienia znaku w podanym przedziale.");
            }

            while (Math.Abs(b - a) > epsilon)
            {
                double srodek = (a + b) / 2;
                double fs = Funkcja(srodek);

                if (Math.Abs(fs) < epsilon)
                {
                    return srodek;
                }

                if (fa * fs < 0)
                {
                    b = srodek;
                    fb = fs;
                }
                else
                {
                    a = srodek;
                    fa = fs;
                }
            }

            return (a + b) / 2;
        }
    }
}