using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW28_11
{
    internal class Hw9
    {
        public void Run(string[] args)
        {
            Console.WriteLine("TASK  9");
            try
            {
                ArrMult(args[0], args[1], args[2]);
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

        public void ArrMult(String rows, String columns, String multFactor)
        {
            int row = Convert.ToInt32(rows);
            int column = Convert.ToInt32(columns);
            int mult = Convert.ToInt32(multFactor);

            int[,] arr = new int[row, column];

            Random rnd = new Random();

            // fill
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    arr[i, j] = rnd.Next(0, 10);
                }
            }
            Console.WriteLine("Array: ");
            PrintGrid(arr);
            Console.WriteLine("Multiplied: ");
            MultGrid(arr, mult);
                

        }
        private void PrintGrid(int[,] array)
        {
            int row = array.GetLength(0);
            int column = array.GetLength(1);

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    Console.Write($"{array[i, j]} ");
                }
                Console.WriteLine();
            }
        }
        private void MultGrid(int[,] array, int num)
        {
            int row = array.GetLength(0);
            int column = array.GetLength(1);

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    Console.Write($"{array[i, j] * num} ");
                }
                Console.WriteLine();
            }
        }
    }
}
