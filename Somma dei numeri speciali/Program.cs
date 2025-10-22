namespace Somma_dei_numeri_speciali
{
    internal class Program
    {
        static bool Speciale(int n)
        {
            if (n % 3 == 0 && n % 5 != 0)
            {
                return true;
            }
            else
            {
                return false;
            }


        }

        static int Somma(int s)
        {
            int c = 0;

            for (int i = 1; i <= s; i++)
            {
                if (Speciale(i) == true)
                {
                    c = c + i;
                }
            }

            return c;
        }

        static void Main(string[] args)
        {
            int num = 50;

            Console.WriteLine(Somma(num));

        }

    }
}
