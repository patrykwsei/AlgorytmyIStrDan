using System;
using System.Collections.Generic;
using System.Linq;
using AlgorytmyStrDan.Modele;

namespace AlgorytmyStrDan.Algorytmy
{
    internal static class AlgorytmEwolucyjny
    {
        private static Random losowanie = new Random();

        public static void Uruchom()
        {
            Console.WriteLine("Algorytm ewolucyjny");
            Console.WriteLine("Funkcja celu: f(x, y) = sin(x) + cos(y)");
            Console.WriteLine();

            Console.Write("Podaj minimalne x: ");
            double minX = double.Parse(Console.ReadLine());

            Console.Write("Podaj maksymalne x: ");
            double maxX = double.Parse(Console.ReadLine());

            Console.Write("Podaj minimalne y: ");
            double minY = double.Parse(Console.ReadLine());

            Console.Write("Podaj maksymalne y: ");
            double maxY = double.Parse(Console.ReadLine());

            Console.Write("Podaj rozmiar populacji: ");
            int rozmiarPopulacji = int.Parse(Console.ReadLine());

            Console.Write("Podaj liczbę pokoleń: ");
            int liczbaPokolen = int.Parse(Console.ReadLine());

            if (minX >= maxX || minY >= maxY || rozmiarPopulacji < 2 || liczbaPokolen <= 0)
            {
                Console.WriteLine("Podano nieprawidłowe dane.");
                return;
            }

            Osobnik najlepszy = Oblicz(
                minX,
                maxX,
                minY,
                maxY,
                rozmiarPopulacji,
                liczbaPokolen
            );

            Console.WriteLine();
            Console.WriteLine("Najlepszy znaleziony osobnik:");
            Console.WriteLine($"x = {najlepszy.X}");
            Console.WriteLine($"y = {najlepszy.Y}");
            Console.WriteLine($"wartość funkcji = {najlepszy.Wartosc}");
        }

        private static Osobnik Oblicz(
            double minX,
            double maxX,
            double minY,
            double maxY,
            int rozmiarPopulacji,
            int liczbaPokolen)
        {
            List<Osobnik> populacja = StworzPopulacje(
                rozmiarPopulacji,
                minX,
                maxX,
                minY,
                maxY
            );

            for (int pokolenie = 0; pokolenie < liczbaPokolen; pokolenie++)
            {
                populacja = populacja
                    .OrderByDescending(osobnik => osobnik.Wartosc)
                    .ToList();

                List<Osobnik> nowaPopulacja = new List<Osobnik>();

                nowaPopulacja.Add(populacja[0]);
                nowaPopulacja.Add(populacja[1]);

                while (nowaPopulacja.Count < rozmiarPopulacji)
                {
                    Osobnik rodzic1 = WybierzTurniejowo(populacja);
                    Osobnik rodzic2 = WybierzTurniejowo(populacja);

                    Osobnik dziecko = Krzyzuj(rodzic1, rodzic2);

                    Mutuj(dziecko, minX, maxX, minY, maxY);

                    dziecko.Wartosc = FunkcjaCelu(dziecko.X, dziecko.Y);

                    nowaPopulacja.Add(dziecko);
                }

                populacja = nowaPopulacja;
            }

            return populacja
                .OrderByDescending(osobnik => osobnik.Wartosc)
                .First();
        }

        private static List<Osobnik> StworzPopulacje(
            int rozmiarPopulacji,
            double minX,
            double maxX,
            double minY,
            double maxY)
        {
            List<Osobnik> populacja = new List<Osobnik>();

            for (int i = 0; i < rozmiarPopulacji; i++)
            {
                Osobnik osobnik = StworzLosowegoOsobnika(minX, maxX, minY, maxY);
                populacja.Add(osobnik);
            }

            return populacja;
        }

        private static Osobnik StworzLosowegoOsobnika(
            double minX,
            double maxX,
            double minY,
            double maxY)
        {
            double x = LosujDouble(minX, maxX);
            double y = LosujDouble(minY, maxY);

            return new Osobnik
            {
                X = x,
                Y = y,
                Wartosc = FunkcjaCelu(x, y)
            };
        }

        private static Osobnik WybierzTurniejowo(List<Osobnik> populacja)
        {
            Osobnik pierwszy = populacja[losowanie.Next(populacja.Count)];
            Osobnik drugi = populacja[losowanie.Next(populacja.Count)];

            if (pierwszy.Wartosc > drugi.Wartosc)
            {
                return pierwszy;
            }

            return drugi;
        }

        private static Osobnik Krzyzuj(Osobnik rodzic1, Osobnik rodzic2)
        {
            return new Osobnik
            {
                X = (rodzic1.X + rodzic2.X) / 2,
                Y = (rodzic1.Y + rodzic2.Y) / 2
            };
        }

        private static void Mutuj(
            Osobnik osobnik,
            double minX,
            double maxX,
            double minY,
            double maxY)
        {
            double szansaMutacji = 0.2;
            double silaMutacji = 0.1;

            if (losowanie.NextDouble() < szansaMutacji)
            {
                osobnik.X += LosujDouble(-silaMutacji, silaMutacji);
            }

            if (losowanie.NextDouble() < szansaMutacji)
            {
                osobnik.Y += LosujDouble(-silaMutacji, silaMutacji);
            }

            osobnik.X = Ogranicz(osobnik.X, minX, maxX);
            osobnik.Y = Ogranicz(osobnik.Y, minY, maxY);
        }

        private static double FunkcjaCelu(double x, double y)
        {
            return Math.Sin(x) + Math.Cos(y);
        }

        private static double LosujDouble(double min, double max)
        {
            return min + losowanie.NextDouble() * (max - min);
        }

        private static double Ogranicz(double wartosc, double min, double max)
        {
            if (wartosc < min)
            {
                return min;
            }

            if (wartosc > max)
            {
                return max;
            }

            return wartosc;
        }
    }
}