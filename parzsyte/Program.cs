using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace parzsyte
{
    class Parzysta
    {

        public void showNumbersA(int limit)
        {

            for (int i = 0; i <= limit; i++)
            {

                if (i % 2 == 0)
                {

                    Console.WriteLine(i + "EVEN");

                }
                else
                {

                    Console.WriteLine(i + "ODD");

                }

            }

        }


        public void showNumbersB(int limit)
        {

            for (int i = 0; i <= limit; i++)
            {

                string message = (i % 2 == 0) ? "EVEN" : "ODD";

                Console.WriteLine(i + message);

            }

        }


        public void showNumbersC(int limit)
        {

            for (int i = 0; i <= limit; i++)
            {

                Console.WriteLine(i+ ((i % 2 == 0) ? "EVEN" : "ODD"));

            }

        }



        public void showNumbersM(int limit)
        {
            for(int i=0; i<=limit; i++)
            {
             Console.WriteLine($"{i} {( (i % 2 == 0) ? "EVEN" : "ODD") }");
            }
        }

    }



    internal class Program
    {
        static void Main(string[] args)
        {
            Parzysta parzysta = new Parzysta();
            Console.WriteLine("A----");
            parzysta.showNumbersA(5);
            Console.WriteLine("-----");
            parzysta.showNumbersA(10);
            Console.WriteLine("-----");
            parzysta.showNumbersA(0);
            Console.WriteLine("B----");
            parzysta.showNumbersB(5);
            Console.WriteLine("-----");
            parzysta.showNumbersB(10);
            Console.WriteLine("-----");
            parzysta.showNumbersB(0);
            Console.WriteLine("C----");
            parzysta.showNumbersC(5);
            Console.WriteLine("-----");
            parzysta.showNumbersC(10);
            Console.WriteLine("-----");
            parzysta.showNumbersC(0);
            Console.WriteLine("M----");
            parzysta.showNumbersM(5);
            Console.WriteLine("-----");
            parzysta.showNumbersM(10);






        }
    }
}
