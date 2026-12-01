using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Exceptions
    {
        public void Run()
        {
            Console.WriteLine("Винятки, обробка виняткових ситуацій (Exception Handling)");
            try
            {
                Console.WriteLine("Enter line of text: ");
                String? line = Console.ReadLine();
                Console.WriteLine(Factor(1,10));
            }
            catch(ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"ArgumentException: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"OverflowException: {ex.Message}");
            }

            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Execution error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Undefined Exception: {ex.Message}"); // any exception
            }                                                         // that wasnt above
            finally
            {
                Console.WriteLine("Finally"); // always activates
            }


        }

        private int Factor(int from, int to)
        {
            if (from <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(from),
                    $"Argument must be positive");
            }
            if (to <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(to),
                    $"Argument must be positive");
            }
            if (from > to)
            {
                throw new ArgumentException(
                    $"Argument '{nameof(from)}' must not be bigger than argument '{nameof(to)}'");
            }
            long mult = 1;
            for (int i = from; i <= to; i++)
            {
                mult *= i;
                if (mult > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow");
                }
            }
            return (int)mult;
        }

        private void StringToInt()
        {
            Console.WriteLine("Enter line of text: ");
            String? line = Console.ReadLine();
            if (line == null)
            {
                throw new NullReferenceException("Null got as ReadLine");
            }
            if (line.Length == 0)
            {
                throw new FormatException("Emptry string converstion");
            }
            long res = 0;
            foreach (char ch in line)
            {
                int digit = (int)(ch - '0');
                if (digit < 0 || digit > 9)
                {
                    throw new FormatException($"Non-digit symbol '{ch}' (code {(int)ch}) detected");
                }
                res = (res * 10) + digit;
                if(res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow");
                }
            }
            Console.WriteLine($"Converted to string: {res}");

        }

        private void StringToBinary()
        {
            Console.WriteLine("Enter line of text: ");
            String? line = Console.ReadLine();
            if (line == null)
            {
                throw new NullReferenceException("Null got as ReadLine");
            }
            if (line.Length == 0)
            {
                throw new FormatException("Emptry string converstion");
            }
            long res = 0;
            foreach (char ch in line)
            {
                int digit = (int)(ch - '0');
                if (digit < 0 || digit > 1)
                {
                    throw new FormatException($"Digit not 0/1 '{ch}' (code {(int)ch}) detected");
                }
                res = (res * 2) + digit;
                if (res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow");
                }
            }
            Console.WriteLine($"Converted to string: {res}");

        }

        //private long StringToMultiply()
        //{

        //    //long res;
        //    //try
        //    //{
        //    //    String[] parts = line.Split("*");
        //    //    foreach (String dig in parts)
        //    //    {
        //    //        res *= IntFromString(str);
        //    //    }
        //    //    Console.WriteLine();
        //    //}
        //    //if (line == null)
        //    //{
        //    //    throw new NullReferenceException("Null got as ReadLine");
        //    //}
        //    //if (line.Length == 0)
        //    //{
        //    //    throw new FormatException("Emptry string converstion");
        //    //}
        //    //long res = 1;
        //    //foreach (char ch in line)
        //    //{
        //    //    int digit = (int)(ch - '0');
        //    //    if (digit == 42)
        //    //    {

        //    //    }
        //    //    else if (digit >= 0 || digit <= 9)
        //    //    {
        //    //        res = res * digit;
        //    //    }
        //    //    else
        //    //    {
        //    //        throw new FormatException(
        //    //            $"Digit not 0/1 '{ch}' (code {(int)ch}) detected");
        //    //    }
        //    //    if (res > int.MaxValue)
        //    //    {
        //    //        throw new OverflowException("Integer overflow");
        //    //    }
        //    //}
        //    //return res;

        //}


    }
}
