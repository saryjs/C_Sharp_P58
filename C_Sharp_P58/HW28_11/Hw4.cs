using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW28_11
{
    internal class Hw4
    {
        public void Run()
        {
            Console.WriteLine("TASK  4");
            int[,] arr1 = new int[3, 3] {
                {1, 2, 3 },
                {2, 3, 4 },
                {3, 4, 5}
            };
            int[,] arr2 = new int[3, 3] {
                {4, 8, 5 },
                {9, 2, 4 },
                {4, 8, 7 }
            };
            Console.WriteLine("GRID 1: ");
            PrintGrid(arr1);
            Console.WriteLine("GRID 2: ");
            PrintGrid(arr2);
            Console.WriteLine("Enter number to multiply grid 1: ");
            int multF = Convert.ToInt32(Console.ReadLine());
            MultGrid(arr1, multF);
            Console.WriteLine("Enter number to multiply grid 2: ");
            multF = Convert.ToInt32(Console.ReadLine());
            MultGrid(arr2, multF);
            Console.WriteLine("Sum of grids: ");
            AddGrid(arr1, arr2);
            Console.WriteLine("Mult of grids: ");
            Mult2Grid(arr1, arr2);

        }
        private void MultGrid(int[,] array, int num)
        {
            int row = array.GetLength(0);
            int column = array.GetLength(1);

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    Console.Write($"{array[i,j] * num} ");
                }
                Console.WriteLine();
            }
        }
        private void AddGrid(int[,] arr1, int[,] arr2)
        {
            int row = arr1.GetLength(0);
            int column = arr1.GetLength(1);
            
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    Console.Write($"{arr1[i, j] + arr2[j, i]} ");
                }
                Console.WriteLine();
            }
        }
        private void Mult2Grid(int[,] arr1, int[,] arr2)
        {
            int row = arr1.GetLength(0);
            int column = arr1.GetLength(1);
            
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    int sum = 0;
                    for (int b = 0; b < column; b++)
                    {
                        sum += arr1[i, b] * arr2[b, j];
                    }
                    Console.Write($"{sum} ");
                }
                Console.WriteLine();
            }
        }
        private void PrintGrid(int[,] array)
        {
            int row = array.GetLength(0);
            int column = array.GetLength(1);

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    Console.Write($"{array[i,j]} ");
                }
                Console.WriteLine();
            }
        }
    }
}
