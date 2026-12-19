using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Intro
    {
        public void Run()
        {
            Console.WriteLine("Generics - узагальнене програмування");

            Console.WriteLine(FirstG<int>(10,20));
            Console.WriteLine(MaxG<int>(2,12));
            Console.WriteLine(MaxG<string>("2","12"));
            Console.WriteLine(MaxG<int>(5, 10, 3));
            Console.WriteLine("Max params");
            Console.WriteLine(Max<int>(10, 50, 21, 51, 62,2, 16));
            Console.WriteLine(Min<int>(10, 50, 21, 51, 62,2, 16));
            Console.WriteLine("Sum: ");
            Console.WriteLine(Sum<int>(1,2,3,4,5));
            Console.WriteLine(Sum<string>("1","2","3","4","5"));
            Console.WriteLine("Stack: ");
            Stack<int> stack = new();
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            try
            {
                while(true) Console.WriteLine(stack.Pop());
            }
            catch
            {
                Console.WriteLine("--- END ---");
            }
            Console.WriteLine("Queue: ");
            Queue<int> queue = new();
            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);
            try
            {
                while(true) Console.WriteLine(queue.Dequeue());
            }
            catch
            {
                Console.WriteLine("--- END ---");
            }
        }

        // варіадичні функції\методи або "варіадики" (vardiadic) -
        // такі, що можуть приймати довільну кількість аргументів
        // одного типу. Оголошуються з оператором "params" 
        public T Sum<T>(params T[] args)
        {
            dynamic s = (dynamic)args[0]!;
            foreach (T x in args.Skip(1))
            {
                s += (dynamic)x!;
            }
            return s;
        }
        public T Max<T>(params T[] args) where T : IComparable<T>
        {
            T max = args[0];
            foreach (T x in args)
            {
                if (x.CompareTo(max) > 0)
                {
                    max = x;
                }
            }
            return max;
        }
        public T Min<T>(params T[] args) where T : IComparable<T>
        {
            T min = args[0];
            foreach (T x in args)
            {
                if (x.CompareTo(min) < 0)
                {
                    min = x;
                }
            }
            return min;
        }

        // якщо над типами передбачаються операції, то необхідно
        // додати обмеженння щодо припустимих типів
        public T MaxG<T>(T x, T y) where T : IComparable<T> =>
            x.CompareTo(y) > 0 ? x : y;

        public T MaxG<T>(T x, T y, T z) where T : IComparable<T> {
            T max = x;
            if (y.CompareTo(max) > 0)
            {
                max = y;
            }
            if (z.CompareTo(max) > 0)
            {
                max = z;
            }
            return max;
        }


        public T FirstG<T>(T x, T y) => x;
    }
}

/*Generics - узагальнене програмування
 * Можна розглядати як розвиток шаблонного (template) програмування у С++
 * Проте
 * - template швидше є "заготовкою" за якой компілятор створює копії
 *      під кожен знайдений тип
 * - Generic дозволяє прямо передавати тип даних без необхідності
 *      створення копій
 * 
 * Узагальнене програмування - створення коду, який придатний для роботи
 * з різними типами даних, які передаються в якості додаткового параметра
 */