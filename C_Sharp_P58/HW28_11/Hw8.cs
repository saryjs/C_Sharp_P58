using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW28_11
{
    internal class Hw8
    {
        public void Run(string[] args)
        {
            Console.WriteLine("TASK  8");
            try
            {
                Cypher(args[0], args[1]);
            }
            catch(NullReferenceException ex)
            {
                Console.WriteLine($"NullReferenceException: {ex.Message}");
            }
            catch(FormatException ex)
            {
                Console.WriteLine($"FormatException: {ex.Message}");
            }
            catch(OverflowException ex)
            {
                Console.WriteLine($"OverflowException: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Finished");
            }
        }

        public void Cypher(String text, string shift)
        {
            String line = text;
            int move = Convert.ToInt32(shift);
            StringBuilder sb = new();
            foreach (char ch in line)
            {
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
                    sb.Append(current);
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
