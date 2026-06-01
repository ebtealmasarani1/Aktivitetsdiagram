namespace Aktivitetsdiagram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ex1();
            //Ex2();
            //Ex3();
            Ex4();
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

