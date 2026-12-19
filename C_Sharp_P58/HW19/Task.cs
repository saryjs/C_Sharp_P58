using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW19
{
    internal class Task
    {
        public void Run()
        {
            Task6();
        }

        public void Task1()
        {
            Product mouse = new("Mouse1", 120, 99);
            Console.WriteLine(mouse);
            mouse.LowerPrice(10, 10);
            Console.WriteLine(mouse);
        }

        public void Task2()
        {
            Kettle kettle = new("Kettle1", "Kettle1Desc", "whiiiiiiiiiiiiiiiiiii");
            kettle.Show();
            kettle._Sound();
            kettle._Desc();

            Microwave mw = new("Microwave1", "Microwave1Desc", "mmmmmmmmmmmmmmmm");
            mw._Sound();
            Automobile am = new("Automobile1", "Automobile1Desc", "vroom");
            am._Desc();
            Vessel boat = new("Vessel1", "its a boat", "horn sound");
            boat.Show();
        }

        public void Task3()
        {
            Violin violin = new("Violin", "violin description", "violin sounds", "made for violing");
            violin.Show();
            violin._Sound();
            violin._Desc();
            violin.Hist();
        }

        public void Task4()
        {
            President president = new();
            president.Print();
        }

        public void Task5()
        {
            Course c1 = new("Course1", "10 days");
            OnlineCourse c2 = new("OnlineCourse2", "120 years", "Skype");

            Console.WriteLine(c1);
            Console.WriteLine(c2);
        }

        public void Task6()
        {
            Products[] products =
            {
                new Electronics(100),
                new Furniture(100),
            };
            Console.WriteLine("Discount (price 100): ");
            foreach (var item in products)
            {
                Console.WriteLine(item);
                item.CalculateDiscout();
                Console.WriteLine(item);
            }
        }
    }

    internal class Products // product taken
    {
        public long Price { get; set; }

        public Products(long price)
        {
            Price = price;
        }

        public virtual void CalculateDiscout() { Console.WriteLine("uh"); }

        public override string ToString()
        {
            return $"${Price}";
        }
    }
    internal class Electronics : Products
    {
        public Electronics(long price) : base(price)
        {
            Price = price;
        }
        public override void CalculateDiscout() {
            Price = (Price / 100) * 80;
        }
    }
    internal class Furniture : Products
    {
        public Furniture(long price) : base(price)
        {
            Price = price;
        }
        public override void CalculateDiscout() {
            Price = (Price / 100) * 20;
        }
    }








    internal class Course
    {
        public String Name { get; set; }
        public String Duration { get; set; }

        public Course(String name, String duration)
        {
            Name = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"{Name}: Lasts for {Duration}";
        }
    }

    internal class OnlineCourse : Course
    {
        public String Info { get; set; }

        public OnlineCourse(String name, String dur, String info) : base(name,dur)
        {
            Name = name;
            Duration = dur;
            Info = info;
        }

        public override string ToString()
        {
            return $"{Name}: Is in {Info}, Lasts for {Duration}";
        }
    }





    internal class Worker
    {
        public void Print()
        {
            Console.WriteLine("Printed by worker");
        }
    }

    #region
    internal class President : Worker
    {
        public void Print()
        {
            Console.WriteLine("President presidnt print");
        }
    }
    internal class Security : Worker
    {
        public void Print()
        {
            Console.WriteLine("Security security print");
        }
    }
    internal class Manager : Worker
    {
        public void Print()
        {
            Console.WriteLine("Manager print print");
        }
    }
    internal class Engineer : Worker
    {
        public void Print()
        {
            Console.WriteLine("Engineer print engineer");
        }
    }
    #endregion



    #region
    internal class Instrument
    {
        public String Name { get; set; }
        public String Sound { get; set; }
        public String Desc { get; set; }
        public String History { get; set; }

        public void _Sound()
        {
            Console.WriteLine(Sound);
        }
        public void Show()
        {
            Console.WriteLine(Name);
        }
        public void _Desc()
        {
            Console.WriteLine(Desc);
        }
        public void Hist()
        {
            Console.WriteLine(History);
        }

        public Instrument(String name, String desc, String sound, String history)
        {
            Name = name;
            Desc = desc;
            Sound = sound;
            History = history;
        }

        public override string ToString()
        {
            return $"{Name} ({Desc}) - makes '{Sound}' sound [History: {History}]";
        }
    }

    internal class Skripka : Instrument
    {
        public Skripka(String name, String desc, String sound, String history) : base(name, desc, sound, history) { }
    }
    internal class Trombone : Instrument
    {
        public Trombone(String name, String desc, String sound, String history) : base(name, desc, sound, history) { }
    }
    internal class Ukulele : Instrument
    {
        public Ukulele(String name, String desc, String sound, String history) : base(name, desc, sound, history) { }
    }
    internal class Violin : Instrument
    {
        public Violin(String name, String desc, String sound, String history) : base(name, desc, sound, history) { }
    }
    #endregion




    #region
    internal class Periphery
    {
        public String Name { get; set; }
        public String Sound { get; set; }
        public String Desc { get; set; }

        public void _Sound()
        {
            Console.WriteLine(Sound);
        }
        public void Show()
        {
            Console.WriteLine(Name);
        }
        public void _Desc()
        {
            Console.WriteLine(Desc);
        }

        public Periphery(String name, String desc, String sound)
        {
            Name = name;
            Desc = desc;
            Sound = sound;
        }

        public override string ToString()
        {
            return $"{Name} ({Desc}) - makes '{Sound}' sound";
        }
    }

    internal class Kettle : Periphery
    {
        public Kettle(String name, String desc, String sound) : base(name, desc, sound) { }
    }
    internal class Microwave : Periphery
    {
        public Microwave(String name, String desc, String sound) : base(name, desc, sound) { }
    }
    internal class Automobile : Periphery
    {
        public Automobile(String name, String desc, String sound) : base(name, desc, sound) { }
    }
    internal class Vessel : Periphery
    {
        public Vessel(String name, String desc, String sound) : base(name, desc, sound) { }
    }
    #endregion




    internal class Money
    {
        public int Bills { get; set; }
        public int Coins { get; set; }

        private void CoinsToBill()
        {
            bool fin = false;
            while (!fin)
            {
                if (Coins > 100)
                {
                    Coins -= 100;
                    Bills += 1;
                }
                else
                {
                    fin = true;
                }
            }
        }

        public void DepositBills(int bills) 
        {
            Bills += bills;
        }
        public void DepositCoins(int coins) 
        {
            Coins += coins;
            CoinsToBill();
        }
        public void WithdrawBills(int bills) 
        {
            Console.WriteLine($"Withdrawn {bills} bills");
            if ((Bills -= bills) < 0) Console.WriteLine("debt");
        }
        public void WithdrawCoins(int coins) 
        {
            if (coins > Coins)
            {
                Coins = 0;
            }
            else
            {
                Coins -= coins;
            }
        }
        public Money(int bills, int coins)
        {
            Bills = bills;
            Coins = coins;
            CoinsToBill();
        }

        public static Money operator +(Money m1, int min)
        {
            if (min < 1 && min > 0)
            {
                m1.Coins += min;
            }
            else
            {
                m1.Bills += min;
            }
            return m1;
        }
        public static Money operator +(Money m1, Money m2)
        {
            m1.Bills += m2.Bills;
            m1.Coins += m2.Coins;
            m1.CoinsToBill();
            return m1;
        }
        public static Money operator -(Money m1, Money m2)
        {
            m1.Bills -= m2.Bills;
            m1.Coins -= m2.Coins;
            m1.CoinsToBill();
            return m1;
        }
        public static Money operator -(Money m1, int min)
        {
            if (min < 1 && min > 0)
            {
                m1.Coins -= min;
            }
            else
            {
                m1.Bills -= min;
            }
            return m1;
        }

        public override string ToString()
        {
            return $"${Bills}.{Coins}";
        }
    }
    internal class Product : Money
    {
        public String Name { get; set; }

        public Product(String name, int bills, int coins) : base(bills, coins)
        {
            Name = name;
            Bills = bills;
            Coins = coins;
        }

        public void LowerPrice(int bills, int coins)
        {
            Bills -= bills;
            Coins -= coins;
        }

        public override string ToString()
        {
            return $"{Name}: ${Bills}.{Coins}";
        }
    }
}
