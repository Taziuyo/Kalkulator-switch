namespace ConsoleApp1
{
    internal class Program
    {








        static void Main(string[] args)
        {
            Console.WriteLine("Kalkulator");
            Console.WriteLine("1. dodawanie");
            Console.WriteLine("2. odejmowanie");
            Console.WriteLine("3. mnożenie");
            Console.WriteLine("4. dzielenie");
            Console.Write("Wybierz działanie (1-4): ");

            string dzialanie = Console.ReadLine();


            bool czyPrawidlowa = int.TryParse(dzialanie, out int dzialanieLiczba);

            if (czyPrawidlowa)
            {
                // odczytaj dwie liczby
                Console.Write("Podaj pierwszą liczbę: ");
                double liczba1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Podaj drugą liczbę: ");
                double liczba2 = Convert.ToDouble(Console.ReadLine());

                double wynik = 0;


                switch (dzialanieLiczba)
                {

                    case 1:
                        wynik = liczba1 + liczba2;
                        //Można z $
                        Console.WriteLine($"Wynik dodawania: {wynik}");
                        break;
                    case 2:
                        wynik = liczba1 - liczba2;
                        Console.WriteLine("Wynik dodawania: {0}", wynik);
                        break;
                    case 3:
                        wynik = liczba1 * liczba2;
                        Console.WriteLine("Wynik dodawania: {0}", wynik);
                        break;
                    case 4:
                        if (liczba2 != 0)
                        {
                            wynik = liczba1 / liczba2;
                            Console.WriteLine("Wynik dodawania: {0}", wynik);

                        }
                        else
                        {
                            Console.WriteLine("Nie można dzielić przez zero!");
                        }
                        break;
                    default:
                        Console.WriteLine("Nie ma takiej opcji.");
                        break;


                }
            }
        }
    }
}



