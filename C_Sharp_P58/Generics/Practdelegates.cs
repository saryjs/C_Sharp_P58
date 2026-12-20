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

        }
        public void Task1()
        {

        }

        delegate void MessagePrinter(String message);

        private void PrintUpper(String message)
        {
            Console.WriteLine(message.ToUpper());
        }
    }
}
