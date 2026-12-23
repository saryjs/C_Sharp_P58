using C_Sharp_P58.Oop;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW23_12
{
    internal class Task
    {
        public void Run()
        {
            Task5();
        }

        public void Task1()
        {
            Array arr1 = new([1, 2, 3, 4, 5, 6]);
            arr1.Show();
            Console.WriteLine();

            Console.WriteLine($"Greater than 2: {arr1.Greater(2)}");
            Console.WriteLine($"Less than 4: {arr1.Less(4)}");
        }
        public void Task2()
        {
            Array arr2 = new([1, 2, 3, 4, 5, 6]);
            arr2.Show();
            Console.WriteLine();

            Console.WriteLine("Show even:");
            arr2.ShowEven();
            Console.WriteLine();
            Console.WriteLine("Show odd:");
            arr2.ShowOdd();
        }

        public void Task3()
        {
            Array arr3 = new([1, 7, 3, 6, 4, 2, 3,4, 4, 5, 6]);
            arr3.Show();
            Console.WriteLine();

            Console.WriteLine($"Unique: {arr3.CountDistinct()}");
            Console.WriteLine($"Equal 4: {arr3.EqualToValue(4)}");
        }

        public void Task4()
        {
            Television tv = new();
            tv.TurnOn();
            tv.TurnOff();
            tv.SetChannel(123);
            Radio radio = new();
            radio.TurnOn();
            radio.TurnOff();
            radio.SetChannel(123);
        }

        public void Task5()
        {
            Login user = new("admin123", "admin@gmail.com");
            user.Validate();
        }
    }

    interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }

    interface IOutput2
    {
        void ShowEven();
        void ShowOdd();
    }

    interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);
    }

    class Array : ICalc, IOutput2, ICalc2
    {
        public int[] Data { get; set; } = [];

        public Array(int[] data)
        {
            Data = data;
        }

        public void Show()
        {
            Console.Write(String.Join(',', Data));
        }
        public void Show(String info)
        {
            Show();
            Console.Write(info);
        }

        //1
        public int Less(int valueToCompare)
        {
            int res = 0;
            foreach (var i in Data)
            {
                if (i < valueToCompare) res += 1;
            }
            return res;
        }
        public int Greater(int valueToCompare)
        {
            int res = 0;
            foreach (var i in Data)
            {
                if (i > valueToCompare) res += 1;
            }
            return res;
        }

        //2
        public void ShowEven()
        {
            foreach (var i in Data)
            {
                if (i % 2 == 0) Console.Write($"{i}, ");
            }
        }
        public void ShowOdd()
        {
            foreach (var i in Data)
            {
                if (i % 2 != 0) Console.Write($"{i}, ");
            }
        }

        //3
        public int CountDistinct()
        {
            int[] arr = [];
            int res = 0;
            foreach (var i in Data)
            {
                if (!arr.Contains(i))
                {
                    arr = [.. arr, i];
                    res += 1;
                }
                else
                {
                    res -= 1;
                }
            }
            return res;
        }

        public int EqualToValue(int valueToCompare)
        {
            int res = 0;
            foreach (var i in Data)
            {
                if (i == valueToCompare) res += 1;
            }
            return res;
        }
    }

    interface IRemoteControl
    {
        void TurnOn();
        void TurnOff();
        void SetChannel(int channel);
    }

    class Television : IRemoteControl
    {
        public bool Status { get; set; }
        public int Channel { get; set; }

        public Television()
        {
            Status = false;
            Channel = 0;
        }

        public void TurnOn() { Status = true; Console.WriteLine("TV on"); }
        public void TurnOff() { Status = false; Console.WriteLine("TV off"); }
        public void SetChannel(int channel) { Channel = channel; Console.WriteLine("TV channel set"); }
    }
    class Radio : IRemoteControl
    {
        public bool Status { get; set; }
        public int Freq { get; set; }

        public Radio()
        {
            Status = false;
            Freq = 0;
        }

        public void TurnOn() { Status = true; Console.WriteLine("Radio on"); }
        public void TurnOff() { Status = false; Console.WriteLine("Radio off"); }
        public void SetChannel(int channel) { Freq = channel; Console.WriteLine("Radio frequency set"); }
    }


    interface IValidator
    {
        void Validate();
    }

    class Login
    {
        public String Password { get; set; }
        public String Email { get; set; }

        public Login(String pass, String em)
        {
            Password = pass;
            Email = em;
        }

        public void Validate()
        {
            Console.Write("Enter email: ");
            String email = Console.ReadLine();
            Console.Write("Enter password: ");
            String passw = Console.ReadLine();

            if (Email == email)
            {
                if (Password == passw)
                {
                    Console.WriteLine("All correct");
                }
                else Console.WriteLine("Wrong password");
            }
            else Console.WriteLine("Wrong email");
        }
    }
}
