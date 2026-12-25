using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks.Dataflow;

namespace C_Sharp_P58.HW25_12_2
{
    internal class Task
    {
        public void Run()
        {
            Task4();
        }

        public void Task1()
        {
            NumMethods([1, 2, 3, 4, 5, 6, 7, 8, 9, 10],
            [
                AllEven,
                AllOdd,
                AllFibonacci,
                AllPrime
            ] );
        }
        
        public void Task2()
        {
            Task2Methods([
                CurrentTime,
                CurrentDate,
                CurrentDay,
                ],
                [
                TriangleArea,
                RectangleArea,
                ]);
        }

        public void Task4()
        {
            StrMethods("Hello world", [
                AllVowels,
                AllCons,
                TotalLength,
                ]);
        }

        //1
        #region

        delegate void NumArray(int[] data);

        private void NumMethods(int[] data, NumArray[] arrs)
        {
            String choice;
            Console.WriteLine($"1. {arrs[0].Method.Name}");
            Console.WriteLine($"2. {arrs[1].Method.Name}");
            Console.WriteLine($"3. {arrs[2].Method.Name}");
            Console.WriteLine($"4. {arrs[3].Method.Name}");
            Console.Write("Select option: ");
            choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    arrs[0](data);
                    break;
                case "2":
                    arrs[1](data);
                    break;
                case "3":
                    arrs[2](data);
                    break;
                case "4":
                    arrs[3](data);
                    break;
                default:
                    Console.WriteLine("Wrong option");
                    break;
            }
        }

        private void AllEven(int[] data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 != 0)
                {
                    data = [.. data[..i], .. data[(i + 1)..]];
                    i -= 1;
                }
            }
            Console.WriteLine($"{String.Join(", ", data)}");
        }
        private void AllOdd(int[] data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 == 0)
                {
                    data = [.. data[..i], .. data[(i + 1)..]];
                    i -= 1;
                }
            }
            Console.WriteLine($"{String.Join(", ", data)}");
        }
        private bool IsFibonacci(int a)
        {
            if (a == 0 || a == 1)
            {
                return true;
            }
            int a1 = 0;
            int b1 = 1;
            int c1 = a1 + b1;
            while (c1 < a)
            {
                a1 = b1;
                b1 = c1;
                c1 = a1 + b1;
            }

            return c1 == a;
        }
        private void AllFibonacci(int[] data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (!IsFibonacci(data[i]))
                {
                    data = [.. data[..i], .. data[(i + 1)..]];
                    i -= 1;
                }
            }
            Console.WriteLine($"{String.Join(", ", data)}");
        }
        private bool IsPrime(int a)
        {
            for (int i = 2; i * i <= a; i++)
            {
                if (a % i == 0) { return false; }
            }
            return true;
        }
        private void AllPrime(int[] data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (!IsPrime(data[i]))
                {
                    data = [.. data[..i], .. data[(i + 1)..]];
                    i -= 1;
                }
            }
            Console.WriteLine($"{String.Join(", ", data)}");
        }

        #endregion

        //2
        #region

        delegate void Action();
        delegate void Func(int side, int height);

        private void Task2Methods(Action[] action, Func[] func)
        {
            String choice;
            Console.WriteLine($"1. {action[0].Method.Name}");
            Console.WriteLine($"2. {action[1].Method.Name}");
            Console.WriteLine($"3. {action[2].Method.Name}");
            Console.WriteLine($"4. {func[0].Method.Name}");
            Console.WriteLine($"5. {func[1].Method.Name}");
            Console.Write("Select option: ");
            choice = Console.ReadLine();
            int side, h;
            switch (choice)
            {
                case "1":
                    action[0]();
                    break;
                case "2":
                    action[1]();
                    break;
                case "3":
                    action[2]();
                    break;
                case "4":
                    Console.Write("Enter side length: ");
                    side = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter height length: ");
                    h = Convert.ToInt32(Console.ReadLine());
                    func[0](side, h);
                    break;
                case "5":
                    Console.Write("Enter side length: ");
                    side = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter height length: ");
                    h = Convert.ToInt32(Console.ReadLine());
                    func[1](side, h);
                    break;
                default:
                    Console.WriteLine("Wrong option");
                    break;
            }
        }

        private void CurrentTime()
        {
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));
        }
        private void CurrentDate()
        {
            Console.WriteLine(DateTime.Now.ToString("yyyy.MM.dd"));
        }
        private void CurrentDay()
        {
            DayOfWeek day = DateTime.Now.DayOfWeek;
            Console.WriteLine(day);
        }

        private void TriangleArea(int side, int height)
        {
            Console.WriteLine($"Area of a triangle is: {0.5 * side * height}");
        }
        private void RectangleArea(int side, int height)
        {
            Console.WriteLine($"Area of a rectangle is: {side * height}");
        }


        #endregion

        //4
        #region

        delegate void StringDg(String data);

        private void StrMethods(String data, StringDg[] arrs)
        {
            String choice;
            Console.WriteLine($"1. {arrs[0].Method.Name}");
            Console.WriteLine($"2. {arrs[1].Method.Name}");
            Console.WriteLine($"3. {arrs[2].Method.Name}");
            Console.Write("Select option: ");
            choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    arrs[0](data);
                    break;
                case "2":
                    arrs[1](data);
                    break;
                case "3":
                    arrs[2](data);
                    break;
                default:
                    Console.WriteLine("Wrong option");
                    break;
            }
        }

        private void AllVowels(String data)
        {
            int res = 0;
            foreach (char i in data)
            {
                if (i == 'a' || i == 'e' || i == 'i' || i == 'o' || i == 'u')
                {
                    res += 1;
                }
            }
            Console.WriteLine($"Number of vowels in {data}: {res}");
        }
        private void AllCons(String data)
        {
            int res = 0;
            foreach (char i in data)
            {
                if (i != 'a' && i != 'e' && i != 'i' && i != 'o' && i != 'u' && i != ' ')
                {
                    res += 1;
                }
            }
            Console.WriteLine($"Number of consonants in {data}: {res}");
        }
        private void TotalLength(String data)
        {
            Console.WriteLine($"Length of {data} is {data.Length}");
        }

        #endregion
    }
}
