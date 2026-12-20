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
            Task1();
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
