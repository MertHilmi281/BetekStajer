using System;

namespace HesapMakinesi
{
    class dikkenar
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 7; i++)
            {
                for (int m = 1; m <= i; m++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }
    }
}