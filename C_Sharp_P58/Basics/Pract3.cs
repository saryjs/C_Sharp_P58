using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Basics
{
    internal class Pract3
    {
        public void Run()
        {
            Task2();
        }
        private void Task1()
        {
            Console.WriteLine("How many numbers in series: ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.Write("Odd numbers: ");
            Console.WriteLine(String.Join(' ', Generators.OddNumbers.Generate(n)));
            Console.Write("Even numbers: ");
            Console.WriteLine(String.Join(' ', Generators.EvenNumbers.Generate(n)));
            Console.Write("Fibonacci numbers: ");
            Console.WriteLine(String.Join(' ', Generators.Fibonacci.Generate(n)));
        }
        private void Task2()
        {
            //Console.Write("Triangle: ");
            //Shapes.Triangle.Draw();
            //Console.Write("Rectangle: ");
            //Shapes.Rectangle.Draw();
            //Console.Write("Square: ");
            //Shapes.Square.Draw();

            Console.WriteLine("Select figure: ");
            var values = Enum.GetValues(typeof(Shapes.Forms));
            foreach (var i in values)
            {
                Console.WriteLine($"{(int)i}: {i.ToString()}");
            }
            int n = Convert.ToInt32(Console.ReadLine());
            switch ((Shapes.Forms)n)
            {
                case Shapes.Forms.Triangle:
                    Shapes.Triangle.Draw();
                    break;
                case Shapes.Forms.Rectangle:
                    Shapes.Rectangle.Draw();
                    break;
                case Shapes.Forms.Square:
                    Shapes.Square.Draw();
                    break;
            }
        }
    }
}

namespace C_Sharp_P58.Generators
{
    public class OddNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i + 1;
            }
            return res;
        }
    }
    public class EvenNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i;
            }
            return res;
        }
    }
    public class Fibonacci
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            int a = 1, b = 1;
            for (int i = 0; i < count; i++)
            {
                res[i] = a;
                (a, b) = (b, a + b);
            }
            return res;
        }
    }
}

namespace C_Sharp_P58.Shapes
{
    internal enum Forms
    {
        Triangle,
        Rectangle,
        Square
    }
    public class Triangle
    {
        static public void Draw()
        {
            Console.WriteLine("Δ");
        }
    }
    public class Rectangle
    {
        static public void Draw()
        {
            Console.WriteLine("▭");
        }
    }
    public class Square
    {
        static public void Draw()
        {
            Console.WriteLine("□");
        }
    }
}