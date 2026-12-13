using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace C_Sharp_P58.Oop
{
    internal class Practice1
    {
        public void Run()
        {
            Array arr = new() { Data = [1, 2, 3, 4, 5] };
            String addon;
            if(arr is IMath math)
            {
                addon = $"Min: {math.Min()}, Max: {math.Max()}, Avg: {math.Avg()}, Includes 3: {math.Search(3)}, Includes 7: {math.Search(7)}";
            }
            else
            {
                addon = "<<END OF MESSAGE>>";
            }
            if(arr is IOutput otp)
            {
                otp.Show();
                Console.WriteLine();
                otp.Show(addon);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Object doesnt implement IOutput");
            }

            if (arr is ISort sort)
            {
                sort.SortDesc();
                arr.Show(" -_ DESC _-");
                Console.WriteLine();
                Console.WriteLine("1. Ascending");
                Console.WriteLine("2. Descending");
                Console.Write("Enter ordering: ");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                    case 2:
                        sort.SortByParam(choice == 1);
                        arr.Show();
                        Console.WriteLine();
                        break;
                    default:
                        Console.WriteLine("Incorrect option");
                        break;
                }
            }
        }
    }

    interface IOutput
    {
        void Show();
        void Show(String info);
    }

    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }
    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }

    class Array : IOutput, IMath, ISort
    {
        public int[] Data { get; set; } = [];

        public float Avg() => (float)Data.Average();

        public int Max() => Data.Max();

        public int Min() => Data.Min();

        public bool Search(int valueToSearch) => Data.Any(x => x == valueToSearch);

        public void Show()
        {
            Console.Write(String.Join(',', Data));
        }
        public void Show(String info)
        {
            Show();
            Console.Write(info);
        }

        public void SortAsc() { Data.Sort(); }

        public void SortByParam(bool isAsc)
        {
            if (isAsc == true)
            {
                SortAsc();
            }
            else
            {
                SortDesc();
            }
        }

        public void SortDesc() => Data.Sort((a,b) => b.CompareTo(a));
    }
}
