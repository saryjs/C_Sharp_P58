using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace C_Sharp_P58.Generics
{
    internal class Practdelegates
    {
        public void Run()
        {
            Task3();
        }
        public void Task1()
        {
            MessagePrinter[] printers = [PrintLower, PrintUpper];
            String message = "Hello";
            Console.WriteLine($"Registered printers: {printers.Length}");
            for(int i = 0; i < printers.Length; i++)
            {
                Console.WriteLine($"{i+1}. {printers[i].Method.Name}");
            }
            Console.Write("Select printer: ");
            int choice = Convert.ToInt32(Console.Read() - '0');
            if (choice > printers.Length || choice <= 0)
            {
                Console.WriteLine("Wrong printer selected");
            }
            else
            {
                printers[choice - 1](message);
            }
        }

        public void Task3()
        {
            Predicate<int>[] tests = [IsEven, IsOdd, IsPrime, IsFibonacci];
            Console.Write("Enter number: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            foreach (var test in tests)
            {
                Console.WriteLine($"{test.Method.Name}: {test(choice)}");
            }
        }

        private bool IsEven(int a)
        {
            return a % 2 == 0 ? true : false;
        }
        private bool IsOdd(int a)
        {
            return a % 2 == 0 ? false : true;
        }
        private bool IsPrime(int a)
        {
            for (int i = 2; i*i <= a; i++)
            {
                if (a % i == 0) { return false; }
            }
            return true;
        }
        private bool IsFibonacci(int a)
        {
            if (a == 0 || a == 1)
            {
                return true;
            }
            int a1 = 0;
            int b1 = 1;
            int c1 = a1 + b1;
            while (c1 < a)
            {
                a1 = b1;
                b1 = c1;
                c1 = a1 + b1;
            }

            return c1 == a;
        }



        delegate void MessagePrinter(String message);

        private void PrintUpper(String message)
        {
            Console.WriteLine(message.ToUpper());
        }
        private void PrintLower(String message)
        {
            Console.WriteLine(message.ToLower());
        }
    }
}
