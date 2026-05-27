namespace Aktivitetsdiagram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ex1();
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

    }
}

