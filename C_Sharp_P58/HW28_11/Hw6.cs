using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW28_11
{
    internal class Hw6
    {
        public void Run()
        {
            Console.WriteLine("TASK  6");
            try
            {
                MakeCapital();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"NullReferenceException: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"FormatException: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"OverflowException: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Finished");
            }
        }
        private void MakeCapital()
        {
            Console.WriteLine("Enter line: ");
            String? expr = Console.ReadLine();
            if (expr == null)
            {
                throw new NullReferenceException("Null got as ReadLine");
            }
            if (expr.Length == 0)
            {
                throw new FormatException("Emptry string converstion");
            }
            bool swapped = false;
            StringBuilder sb = new();
            foreach (char ch in expr)
            {
                if (swapped == false && (ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z'))
                {
                    sb.Append(ch.ToString().ToUpper());
                    swapped = true;
                }
                else if (ch == '.')
                {
                    sb.Append(ch);
                    swapped = false;
                }
                else
                {
                    sb.Append(ch);
                }
            }
            String str = "";
            str = sb.ToString();
            Console.WriteLine($"Capitalized: {str}");
        }
    }
}