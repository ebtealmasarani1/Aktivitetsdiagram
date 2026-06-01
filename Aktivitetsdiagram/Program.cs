namespace Aktivitetsdiagram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ex1();
            //Ex2();
            //Ex3();
            //Ex4();
            //Ex5();
            Ex7();
        }

        private static void Ex1()
        {
            Console.Write("Skriv in ett heltal: ");
            if (int.TryParse(Console.ReadLine(), out var correct))
            {
                if (OddEven(correct))
                {
                    Console.WriteLine("Talet är udda");
                }
                else
                {
                    Console.WriteLine("Talet är jämt");
                }
            }
            else
            {
                Console.WriteLine("Skriv ett heltal,");
            }
        }

        private static void Ex2()
        {
            Console.Write("Skriv in första heltal: ");
            if (int.TryParse(Console.ReadLine(), out var correct1))
            {
                Console.Write("Skriv in andra heltal: ");

                if (int.TryParse(Console.ReadLine(), out var correct2))
                {
                    Comparer(correct1, correct2);
                }
                else
                {
                    Console.WriteLine("Skriv ett heltal, ");
                }
            }
            else
            {
                Console.WriteLine("Skriv ett heltal,");
            }
        }

        private static void Ex3()
        {
            int sum = 0;

            for (int i = 1; i <= 50; i++)
            {
                sum += i;
            }

            Console.WriteLine("Summan är: " + sum);
        }

        private static void Ex4()
        {
            Console.Write("Hur många tempraturer vill du mata in? ");
            int antal= int.Parse(Console.ReadLine());

            double sum =0;

            for(int i = 1;i <= antal; i++)
            {
                Console.Write("Skriv temperatur " + i + ": "); 
                double temp = double.Parse(Console.ReadLine());
                sum += temp;
            }

            double medel = sum / antal;

            Console.WriteLine("Medeltemperaturen är: " + medel);
        }

        private static void Ex5()
        {
            Console.Write("Hur många heltal vill du skriva in? ");

            if (int.TryParse(Console.ReadLine(), out int antal))
            {
                int storst = int.MinValue; //minsta värdet som en int kan ha i C#

                for (int i = 1; i <= antal; i++)
                {
                    Console.Write("Skriv tal: ");

                    if (int.TryParse(Console.ReadLine(), out int temp))
                    {
                        if (temp > storst)
                        {
                            storst = temp;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Felaktig tal, försök igen.");
                        i--; //minskar i med 1 för att kompensera för det ogiltiga talet
                    }
                }

                Console.WriteLine("Största talet är: " + storst);
            }
        }

        //Övning 6 finns en annan plats

        private static void Ex7()
        {
            int[] list = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine("Jämna tal: ");

            foreach (int tal in list)
            {
                if (tal % 2 == 0)
                {
                    Console.WriteLine(tal);
                }
            }
        }

        private static bool OddEven(int correct)
        {
            if (correct % 2 == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private static void Comparer(int x, int y)
        {
            if (x > y)
            {
                Console.WriteLine("Större");
            }
            else if (x == y)
            {
                Console.WriteLine("Lika");
            }
            else
            {
                Console.WriteLine("Mindre");
            }
        }


    }
}

