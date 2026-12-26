using System;

namespace Program
{

    class Program
    {
        static void Main(String[] args)
        {
            Console.WriteLine("Bye World! \n");
            for (int i = 1; i <= 10; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    if (i * j > 9)
                    {
                        Console.Write(" {0}", i * j);
                    }
                    else
                    {
                        Console.Write("  {0}", i * j);
                    }
                }
                Console.WriteLine();
            }

        }
    }
}