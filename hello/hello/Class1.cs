using System;

namespace hello
{
    class Program
    {
        static void Main(string[] args)
        {
            helloEveryone();
            greetWhite();
        }

        static void helloEveryone()
        {
            Console.WriteLine("hello everyone");
        }

        static void greetWhite()
        {
            Console.WriteLine("hello white");
        }

        static void greetBlack()
        {
            Console.WriteLine("hello black");
        }
    }
}
