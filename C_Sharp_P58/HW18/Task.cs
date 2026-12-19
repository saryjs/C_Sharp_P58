using C_Sharp_P58.Basics;
using C_Sharp_P58.Oop;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using static C_Sharp_P58.HW8_12.Task;

namespace C_Sharp_P58.HW18
{
    internal class Task
    {
        public void Run()
        {
            Task6();
        }

        public void Task1()
        {
            Journal jrn = new("office1", "workplace1", "email", "phone", 20);
            Journal jrn2 = new("office1", "workplace1", "email", "phone", 40);
            jrn.PrintData();
            Console.WriteLine("-10");
            jrn -= 10;
            jrn.PrintData();
            Console.WriteLine("+100");
            jrn += 10000;
            jrn.PrintData();
            Console.WriteLine("Shop 2");
            jrn2.PrintData();
            Console.WriteLine($"{(jrn == jrn2)}");
        }

        public void Task2()
        {
            Shop shop = new("shop1", "123st", "email", "phone", 250);
            Shop shop2 = new("shop2", "456st", "email", "phone", 325);
            shop.PrintData();
            Console.WriteLine("-25");
            shop -= 25;
            shop.PrintData();
            Console.WriteLine("+100");
            shop += 100;
            shop.PrintData();
            Console.WriteLine("Shop 2");
            shop2.PrintData();
            Console.WriteLine($"{(shop != shop2)}");
            if (shop.Square < shop2.Square)
            {
                Console.WriteLine($"{shop.Square} < {shop2.Square} ");
            }
            else if (shop.Square > shop2.Square)
            {
                Console.WriteLine($"{shop.Square} > {shop2.Square} ");
            }
            else
            {
                Console.WriteLine($"{shop.Square} = {shop2.Square} ");
            }
        }

        public void Task3() 
        {
            BooksToRead book = new(["Book1", "Book2"]);
            Console.WriteLine(book);
            book += "Book3";
            Console.WriteLine(book);
            book -= "Book4";
            book -= "Book1";
            Console.WriteLine(book);
        }

        public void Task4()
        {
            TemperatureArray temp = new([9, 10, 9, 8, 7, 7, 7]);
            Console.WriteLine(temp);
            temp[3] = 100;
            Console.WriteLine(temp);
            temp.TempAvg();
        }

        public void Task5()
        {
            Fraction frac1 = new(5, 10);
            Fraction frac2 = new(10, 20);

            Fraction fracMult = frac1 * frac2;

            Console.WriteLine(fracMult);
            fracMult.Simple(fracMult);
            Console.WriteLine(fracMult);
        }
        public void Task6()
        {
            Product book = new("book1", 120, 10);
            Console.WriteLine(book);
            book += 240;
            Console.WriteLine("Add 240");
            Console.WriteLine(book);
            book -= 440;
            Console.WriteLine("Remove 440");
            Console.WriteLine(book);
            Product book2 = new("book2", 150, 20);
            Product book3 = new("book3", 70, 10);
            if(book == book2)
            {
                Console.WriteLine("book1 == book2");
            }
            else
            {
                Console.WriteLine("book1 != book2");
            }
            if(book == book3)
            {
                Console.WriteLine("book1 == book3");
            }
            else
            {
                Console.WriteLine("book1 != book3");
            }
        }
    }

    internal class Product
    {
        public String Name { get; set; }
        public long Amount { get; set; }
        public long Price { get; set; }

        public Product(String name, long amount, long price)
        {
            Name = name;
            Amount = amount;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Name} = {Price}uah ({Amount} in stock)";
        }

        public static Product operator +(Product p1, long am)
        {
            p1.Amount += am;
            return p1;
        }
        public static Product operator -(Product p1, long am)
        {
            if ((p1.Amount -= am) < 0) p1.Amount = 0;
            return p1;
        }

        public static bool operator ==(Product p1, Product p2) => p1.Price == p2.Price;
        public static bool operator !=(Product p1, Product p2) => p1.Price == p2.Price;
        public static bool operator <(Product p1, Product p2) => p1.Price < p2.Price;
        public static bool operator >(Product p1, Product p2) => p1.Price > p2.Price;

    }
    internal class Fraction
    {
        public int Numerator { get; set; }
        private int _denominator = 1;
        #region Denominator
        public int Denominator
        {
            get => _denominator;
            set
            {
                if (value == 0)
                {
                    throw new DivideByZeroException("Denominator set to zero");
                }
                _denominator = value;
            }
        }
        #endregion Denominator
        public override string ToString() => $"({Numerator}/{Denominator})";

        public static Fraction operator +(Fraction f1, Fraction f2) => new()
        {
            Numerator = f1.Numerator * f2.Denominator + f2.Numerator * f1.Denominator,
            Denominator = f1.Denominator * f2.Denominator
        };
        public static Fraction operator -(Fraction f1, Fraction f2) => new()
        {
            Numerator = f1.Numerator * f2.Denominator - f2.Numerator * f1.Denominator,
            Denominator = f1.Denominator * f2.Denominator
        };
        public static Fraction operator *(Fraction f1, Fraction f2) => new()
        {
            Numerator = f1.Numerator * f2.Numerator,
            Denominator = f1.Denominator * f2.Denominator
        };
        public static Fraction operator /(Fraction f1, Fraction f2) => new()
        {
            Numerator = f1.Numerator * f2.Denominator,
            Denominator = f1.Denominator * f2.Numerator
        };

        public static bool operator ==(Fraction f1, Fraction f2)
        {
            return f1.Numerator * f2.Denominator == f2.Numerator * f1.Denominator;
        }
        public static bool operator !=(Fraction f1, Fraction f2)
        {
            return f1.Numerator * f2.Denominator != f2.Numerator * f1.Denominator;
        }

        public void Simple(Fraction f1)
        {
            int GCD = 0;
            int a = Numerator;
            int b = Denominator;
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            GCD = a;

            Numerator /= GCD;
            Denominator /= GCD;
        }

        #region Constructors
        public Fraction()
        {
            Numerator = 0;
            Denominator = 1;
        }
        public Fraction(int n)
        {
            Numerator = n;
            Denominator = 1;
        }
        public Fraction(int n, int d)
        {
            Numerator = n;
            Denominator = d;
        }
        #endregion

        public static bool operator true(Fraction f) => f.Numerator != 0;
        public static bool operator false(Fraction f) => f.Numerator == 0;

        public int this[int index]
        {
            get => index switch
            {
                0 => Numerator,
                1 => Denominator,
                _ => throw new IndexOutOfRangeException()
            };
            set
            {
                switch (index)
                {
                    case 0: Numerator = value; break;
                    case 1: Denominator = value; break;
                    default: throw new IndexOutOfRangeException();
                }
            }
        }
    }
    internal class TemperatureArray
    {
        public int[] Temperature { get; set; } = [];

        public TemperatureArray(int[] temps)
        {
            Temperature = temps;
        }
        public override string ToString()
        {
            return $"{String.Join(", ", Temperature)}";
        }

        public void TempAvg()
        {
            Console.WriteLine($"Average: {Temperature.Average()}");
        }

        public int this[int index]
        {
            get => Temperature[index];
            set
            {
                Temperature[index] = value;
            }
        }
    }
    internal class BooksToRead
    {
        public String[] Books { get; set; } = [];

        public BooksToRead(String[] books)
        {
            Books = books;
        }

        public void AddBook(String book)
        {
            Books = [.. Books, book];
        }
        public void DeleteBook(int pos)
        {
            Books = [.. Books[.. pos], .. Books[(pos + 1) ..]];
        }

        public override string ToString()
        {
            return $"{String.Join(", ", Books)}";
        }

        public static BooksToRead operator +(BooksToRead arr, String book)
        {
            return new ([.. arr.Books, book]);
        }
        public static BooksToRead operator -(BooksToRead arr, String book)
        {
            if (arr.Books.Contains(book)) {
                int index = System.Array.IndexOf(arr.Books, book);
                return new ([.. arr.Books[..index], .. arr.Books[(index + 1)..]]);
            }
            else
            {
                Console.WriteLine($"Book ({book}) not found");
                return arr;
            }
        }
        public String this[int index]
        {
            get => Books[index];
            set
            {
                Books[index] = value;
            }
        }
    }
    internal class Shop
    {
        public String Name { get; set; } = "Name Default";
        public String Address { get; set; } = "Address";
        public String SupEmail { get; set; } = "support@email.com";
        public String SupPhone { get; set; } = "+1234566893463";
        public int Square { get; set; } = 0;

        public Shop(String name, String addr, String supE, String supP, int sq)
        {
            Name = name;
            Address = addr;
            SupEmail = supE;
            SupPhone = supP;
            Square = sq;

        }

        public void EnterData()
        {
            Console.WriteLine($"Name: ");
            Name = Console.ReadLine();
            Console.WriteLine($"Address: {Address}");
            Address = Console.ReadLine();
            Console.WriteLine($"Sup Email: {SupEmail}");
            SupEmail = Console.ReadLine();
            Console.WriteLine($"Sup Phone: {SupPhone}");
            SupPhone = Console.ReadLine();
            Console.WriteLine($"Square: {Square}");
            Square = Convert.ToInt32(Console.ReadLine());
        }
        public void PrintData()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Sup Email: {SupEmail}");
            Console.WriteLine($"Sup Phone: {SupPhone}");
            Console.WriteLine($"Square: {Square}");
        }

        public String GetName() { return Name; }
        public void SetName(String nm) { Name = nm; }

        public int GetSquare() { return Square; }
        public void SetSquare(int yr) { Square = yr; }

        public String GetAddress() { return Address; }
        public void SetAddress(String nm) { Address = nm; }

        public String GetSupEmail() { return SupEmail; }
        public void SetSupEmaile(String nm) { SupEmail = nm; }

        public String GetSupPhone() { return SupPhone; }
        public void SetSupPhone(String nm) { SupPhone = nm; }

        public static Shop operator +(Shop s1, int num)
        {
            return new(s1.Name, s1.Address, s1.SupEmail, s1.SupPhone, s1.Square + num);
        }
        public static Shop operator -(Shop s1, int num)
        {
            return new(s1.Name, s1.Address, s1.SupEmail, s1.SupPhone, s1.Square - num);
        }
        public static bool operator ==(Shop s1, Shop s2)
        {
            return s1.Square == s2.Square;
        }
        public static bool operator !=(Shop s1, Shop s2)
        {
            return s1.Square != s2.Square;
        }
        public static bool operator <(Shop s1, Shop s2)
        {
            return s1.Square < s2.Square;
        }
        public static bool operator >(Shop s1, Shop s2)
        {
            return s1.Square > s2.Square;
        }
        public override bool Equals(object? obj)
        {
            if (obj is Shop s)
            {
                return this == s;
            }
            return false;
        }
    }
    internal class Journal
    {
        public String Name { get; set; } = "Name Default";
        public String Description { get; set; } = "Description";
        public String SupEmail { get; set; } = "support@email.com";
        public String SupPhone { get; set; } = "+1234566893463";
        public int Coworkers { get; set; } = 0;

        public Journal(String name, String desc, String supE, String supP, int cw)
        {
            Name = name;
            Description = desc;
            SupEmail = supE;
            SupPhone = supP;
            Coworkers = cw;

        }

        public void EnterData()
        {
            Console.WriteLine($"Name: ");
            Name = Console.ReadLine();
            Console.WriteLine($"Description: {Description}");
            Description = Console.ReadLine();
            Console.WriteLine($"Sup Email: {SupEmail}");
            SupEmail = Console.ReadLine();
            Console.WriteLine($"Sup Phone: {SupPhone}");
            SupPhone = Console.ReadLine();
            Console.WriteLine($"Coworkers: {Coworkers}");
            Coworkers = Convert.ToInt32(Console.ReadLine());
        }
        public void PrintData()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Sup Email: {SupEmail}");
            Console.WriteLine($"Sup Phone: {SupPhone}");
            Console.WriteLine($"Coworkers: {Coworkers}");
        }

        public String GetName() { return Name; }
        public void SetName(String nm) { Name = nm; }

        public int GetCoworkers() { return Coworkers; }
        public void SetCoworkers(int yr) { Coworkers = yr; }

        public String GetDescription() { return Description; }
        public void SetDescription(String nm) { Description = nm; }

        public String GetSupEmail() { return SupEmail; }
        public void SetSupEmaile(String nm) { SupEmail = nm; }

        public String GetSupPhone() { return SupPhone; }
        public void SetSupPhone(String nm) { SupPhone = nm; }

        public static Journal operator +(Journal j1, int num)
        {
            return new(j1.Name, j1.Description, j1.SupEmail, j1.SupPhone, j1.Coworkers + num);
        }
        public static Journal operator -(Journal j1, int num)
        {
            return new(j1.Name, j1.Description, j1.SupEmail, j1.SupPhone, j1.Coworkers - num);
        }
        public static bool operator ==(Journal j1, Journal j2)
        {
            return j1.Coworkers == j2.Coworkers;
        }
        public static bool operator !=(Journal j1, Journal j2)
        {
            return j1.Coworkers != j2.Coworkers;
        }
        public static bool operator <(Journal j1, Journal j2)
        {
            return j1.Coworkers < j2.Coworkers;
        }
        public static bool operator >(Journal j1, Journal j2)
        {
            return j1.Coworkers > j2.Coworkers;
        }
        public override bool Equals(object? obj)
        {
            if (obj is Journal j)
            {
                return this == j;
            }
            return false;
        }
    }
}
