using System;
using AlgorytmyStrDan.Algorytmy;

namespace AlgorytmyStrDan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool dziala = true;

            while (dziala)
            {
                Console.WriteLine();
                Console.WriteLine("=== ALGORYTMY I STRUKTURY DANYCH ===");
                Console.WriteLine("1. Algorytm poszukiwania liczb czworaczych");
                Console.WriteLine("2. Algorytm obliczania wyznacznika macierzy - rozwinięcie Laplace'a");
                Console.WriteLine("3. Poszukiwanie miejsc zerowych funkcji");
                Console.WriteLine("4. Całkowanie metodą Monte Carlo");
                Console.WriteLine("5. Algorytm ewolucyjny");
                Console.WriteLine("0. Wyjście");
                Console.WriteLine();

                Console.Write("Wybierz opcję: ");
                string wybor = Console.ReadLine();

                Console.WriteLine();

                switch (wybor)
                {
                    case "1":
                        LiczbyCzworacze.Uruchom();
                        break;

                    case "2":
                        WyznacznikLaplace.Uruchom();
                        break;

                    case "3":
                        MiejscaZerowe.Uruchom();
                        break;

                    case "4":
                        MonteCarlo.Uruchom();
                        break;

                    case "5":
                        AlgorytmEwolucyjny.Uruchom();
                        break;

                    case "0":
                        dziala = false;
                        break;

                    default:
                        Console.WriteLine("Nieprawidłowy wybór.");
                        break;
                }
            }
        }
    }
}