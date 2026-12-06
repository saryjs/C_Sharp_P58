using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW8_12
{
    internal class Task
    {
        public void Run()
        {
            Task3();
        }

        private void Task1()
        {
            Console.WriteLine("Enter side length: ");
            int sideSize = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter side symbol: ");
            String? symb = Console.ReadLine();
            DrawSquare(sideSize, symb);
        }
        private void Task2()
        {
            Console.WriteLine("Enter palindrome: ");
            String? number = Console.ReadLine();
            if (Palindrome(number))
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }
        }
        private void Task3()
        {
            int[] arrOrg = { 1, 2, 6, -1, 88, 7, 6 };
            int[] arrFlt = {6, 88, 7};
            int[] arrOut = FilterArr(arrOrg, arrFlt);
            foreach (int i in arrOut)
            {
                Console.Write($"{i} ");
            }
        }
        private void DrawSquare(int size, String ch)
        {
            for (int i = 0; i < size; i++)
            {
                Console.Write(ch);
            }
            for (int i = 0; i < size-2; i++)
            {
                Console.WriteLine();
                Console.Write(ch);
                for (int j = 0; j < size-2; j++)
                {
                    Console.Write(" ");
                }
                Console.Write(ch);
            }
            Console.WriteLine();
            for (int i = 0; i < size; i++)
            {
                Console.Write(ch);
            }
        }
        private bool Palindrome(String num)
        {
            int lng = 0;
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] == num[num.Length - i - 1])
                {
                    lng += 1;
                }
            }
            if (lng == num.Length)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private int[] FilterArr(int[] org, int[] flt)
        {
            int[] arrRes = {};
            foreach (int i in org)
            {
                if (!flt.Contains(i))
                {
                    arrRes = [.. arrRes, i];
                }
            }
            return arrRes;
        }
    }
}
