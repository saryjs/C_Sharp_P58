using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW28_11
{
    internal class Hw5
    {
        public void Run()
        {
            Console.WriteLine("TASK  5");
            try
            {
                PlusMinus();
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
        private void PlusMinus()
        {
            Console.WriteLine("Enter math: ");
            String? expr = Console.ReadLine();
            long res = 0;
            if (expr == null)
            {
                throw new NullReferenceException("Null got as ReadLine");
            }
            if (expr.Length == 0)
            {
                throw new FormatException("Emptry string converstion");
            }
            long buffer = 0;
            int plmin = 1;
            foreach (char ch in expr)
            {
                int digit = (int)(ch - '0');
                if (digit >= 0 && digit <= 9)
                {
                    buffer = (buffer * 10) + digit;
                }
                else if (ch == '+' || ch == '-')
                {
                    res += plmin * buffer;
                    if (res > int.MaxValue)
                    {
                        throw new OverflowException("Integer overflow");
                    }
                    buffer = 0;
                    if (ch == '+') { plmin = 1; }
                    else { plmin = -1; }
                }
                else
                {
                    throw new FormatException($"Non-digit symbol '{ch}' (code {(int)ch}) detected");
                }
            }
            res += plmin * buffer;
            Console.WriteLine($"Total: {res}");
        }
    }
}
