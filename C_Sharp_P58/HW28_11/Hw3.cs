using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW28_11
{
    internal class Hw3
    {
        public void Run()
        {
            Console.WriteLine("TASK 3");
            Console.WriteLine("Enter line of text: ");
            String line = Console.ReadLine();
            Console.WriteLine("Enter move amount: ");
            int move = Convert.ToInt32(Console.ReadLine());
            StringBuilder sb = new();
            foreach (char ch in line)
            {
                if(ch > 96 && ch < 123)
                {
                    char current = ch;
                    if (ch + move > 122)
                    {
                        current = (char)(97 + (move - (122 - ch))-1);
                    }
                    else if (ch + move < 97)
                    {
                        current = (char)(122 + (move - (97 - ch))+1);
                    }
                    else
                    {
                        current = (char)(current + move);
                    }
                    sb.Append(current);
                }
                if(ch > 64 && ch < 91)
                {
                    char current = ch;
                    if (ch + move > 90)
                    {
                        current = (char)(65 + (move - (90 - ch))-1);
                    }
                    else if (ch + move < 65)
                    {
                        current = (char)(90 + (move - (65 - ch))+1);
                    }
                    else
                    {
                        current = (char)(current + move);
                    }
                    sb.Append(current);
                }
            }
            String str = "";
            str = sb.ToString();
            Console.WriteLine($"Shifted by {move}: {str}");

            Console.WriteLine();
            for (int i = 1; i < 27; ++i)
            {
                StringBuilder sb1 = new();
                foreach (char ch in str)
                {
                    move = i;
                    if (ch > 96 && ch < 123)
                    {
                        char current = ch;
                        if (ch + move > 122)
                        {
                            current = (char)(97 + (move - (122 - ch)) - 1);
                        }
                        else if (ch + move < 97)
                        {
                            current = (char)(122 + (move - (97 - ch)) + 1);
                        }
                        else
                        {
                            current = (char)(current + move);
                        }
                        sb1.Append(current);
                    }
                    if (ch > 64 && ch < 91)
                    {
                        char current = ch;
                        if (ch + move > 90)
                        {
                            current = (char)(65 + (move - (90 - ch)) - 1);
                        }
                        else if (ch + move < 65)
                        {
                            current = (char)(90 + (move - (65 - ch)) + 1);
                        }
                        else
                        {
                            current = (char)(current + move);
                        }
                        sb1.Append(current);
                    }
                }
                String decode = "";
                decode = sb1.ToString();
                if (decode == line)
                {
                    Console.WriteLine($"{move}.{decode} <");
                }
                else
                {
                    Console.WriteLine($"{move}.{decode}");
                }
            }
        }
    }
}
