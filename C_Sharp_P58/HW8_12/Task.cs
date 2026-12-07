using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW8_12
{
    internal class Task
    {
        public void Run()
        {
            Task7();
        }

        private void Task1()
        {
            Console.WriteLine("Enter side length: ");
            int sideSize = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter side symbol: ");
            String? symb = Console.ReadLine();
            DrawSquare(sideSize, symb);
        }
        private void Task2()
        {
            Console.WriteLine("Enter palindrome: ");
            String? number = Console.ReadLine();
            if (Palindrome(number))
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }
        }
        private void Task3()
        {
            int[] arrOrg = { 1, 2, 6, -1, 88, 7, 6 };
            int[] arrFlt = {6, 88, 7};
            int[] arrOut = FilterArr(arrOrg, arrFlt);
            foreach (int i in arrOut)
            {
                Console.Write($"{i} ");
            }
        }
        private void Task4()
        {
            WebSite site = new()
            {
                Name = "YouTube",
                Path = "https://www.youtube.com",
                Description = "Watch and upload videos",
                IpAddress = "(totally real ip adress)"
            };

            site.PrintData();
            site.SetName("Utub");
            site.PrintData();
            Console.WriteLine($"Path - {site.GetPath()}");
        }
        private void Task5()
        {
            Journal jrn = new()
            {
                Name = "Journal1",
                Year = 2000,
                Description = "Journal about journaling",
                SupEmail = "journal@noreply",
                SupPhone = "+1234"
            };

            jrn.PrintData();
            jrn.SetName("Jrnl1");
            jrn.PrintData();
            Console.WriteLine($"Year - {jrn.GetYear()}");
        }
        private void Task6()
        {
            Shop shop = new()
            {
                Name = "ATB",
                Address = "123 st.",
                Description = "Shop with things you can buy",
                SupEmail = "shop@gmail.com",
                SupPhone = "+5678"
            };

            shop.PrintData();
            shop.SetName("Tavriya");
            shop.PrintData();
            Console.WriteLine($"Address - {shop.GetAddress()}");
        }
        private void Task7()
        {
            Reservour reserv = new()
            {
                Volume = 100,
                Material = "water"
            };

            reserv.PrintData();
            reserv.SetVolume(0);
            reserv.PrintData();
            Console.WriteLine($"Fill - {reserv.GetFill()}");
        }
        private void DrawSquare(int size, String ch)
        {
            for (int i = 0; i < size; i++)
            {
                Console.Write(ch);
            }
            for (int i = 0; i < size-2; i++)
            {
                Console.WriteLine();
                Console.Write(ch);
                for (int j = 0; j < size-2; j++)
                {
                    Console.Write(" ");
                }
                Console.Write(ch);
            }
            Console.WriteLine();
            for (int i = 0; i < size; i++)
            {
                Console.Write(ch);
            }
        }
        private bool Palindrome(String num)
        {
            int lng = 0;
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] == num[num.Length - i - 1])
                {
                    lng += 1;
                }
            }
            if (lng == num.Length)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private int[] FilterArr(int[] org, int[] flt)
        {
            int[] arrRes = {};
            foreach (int i in org)
            {
                if (!flt.Contains(i))
                {
                    arrRes = [.. arrRes, i];
                }
            }
            return arrRes;
        }

    internal class WebSite
    {
        public String Name { get; set; } = "Name Default";
        public String Path { get; set; } = "/path_default";
        public String Description { get; set; } = "Site Default ";
        public String IpAddress { get; set; } = "Ip Default ";

        public void EnterData()
        {
            Console.WriteLine($"Name: ");
            Name = Console.ReadLine();
            Console.WriteLine($"Path: {Path}");
            Path = Console.ReadLine();
            Console.WriteLine($"Description: {Description}");
            Description = Console.ReadLine();
            Console.WriteLine($"Ip Address: {IpAddress}");
            IpAddress = Console.ReadLine();
        }
        public void PrintData()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Path: {Path}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Ip Address: {IpAddress}");
        }

        public String GetName() { return Name; }
        public void SetName(String nm) { Name = nm; }

        public String GetPath() { return Path; }
        public void SetPath(String nm) { Path = nm; }

        public String GetDescription() { return Description; }
        public void SetDescription(String nm) { Description = nm; }

        public String GetIpAddress() { return IpAddress; }
        public void SetIpAddresse(String nm) { IpAddress = nm; }

    }
    internal class Journal
    {
        public String Name { get; set; } = "Name Default";
        public int Year { get; set; } = 1970;
        public String Description { get; set; } = "Description";
        public String SupEmail { get; set; } = "support@email.com";
        public String SupPhone { get; set; } = "+1234566893463";

        public void EnterData()
        {
            Console.WriteLine($"Name: ");
            Name = Console.ReadLine();
            Console.WriteLine($"Year: {Year}");
            Year = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Description: {Description}");
            Description = Console.ReadLine();
            Console.WriteLine($"Sup Email: {SupEmail}");
            SupEmail = Console.ReadLine();
            Console.WriteLine($"Sup Phone: {SupPhone}");
            SupPhone = Console.ReadLine();
        }
        public void PrintData()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Sup Email: {SupEmail}");
            Console.WriteLine($"Sup Phone: {SupPhone}");
        }

        public String GetName() { return Name; }
        public void SetName(String nm) { Name = nm; }

        public int GetYear() { return Year; }
        public void SetYear(int yr) { Year = yr; }

        public String GetDescription() { return Description; }
        public void SetDescription(String nm) { Description = nm; }

        public String GetSupEmail() { return SupEmail; }
        public void SetSupEmaile(String nm) { SupEmail = nm; }

        public String GetSupPhone() { return SupPhone; }
        public void SetSupPhone(String nm) { SupPhone = nm; }

    }
    internal class Shop
    {
        public String Name { get; set; } = "Name Default";
        public String Address { get; set; } = "Address";
        public String Description { get; set; } = "Description";
        public String SupEmail { get; set; } = "support@email.com";
        public String SupPhone { get; set; } = "+1234566893463";

        public void EnterData()
        {
            Console.WriteLine($"Name: ");
            Name = Console.ReadLine();
            Console.WriteLine($"Address: {Address}");
            Address = Console.ReadLine();
            Console.WriteLine($"Description: {Description}");
            Description = Console.ReadLine();
            Console.WriteLine($"Sup Email: {SupEmail}");
            SupEmail = Console.ReadLine();
            Console.WriteLine($"Sup Phone: {SupPhone}");
            SupPhone = Console.ReadLine();
        }
        public void PrintData()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Sup Email: {SupEmail}");
            Console.WriteLine($"Sup Phone: {SupPhone}");
        }

        public String GetName() { return Name; }
        public void SetName(String nm) { Name = nm; }

        public String GetAddress() { return Address; }
        public void SetAddress(String nm) { Address = nm; }

        public String GetDescription() { return Description; }
        public void SetDescription(String nm) { Description = nm; }

        public String GetSupEmail() { return SupEmail; }
        public void SetSupEmaile(String nm) { SupEmail = nm; }

        public String GetSupPhone() { return SupPhone; }
        public void SetSupPhone(String nm) { SupPhone = nm; }

    }

        public class Reservour
        {
            public int Volume { get; set; } = 0;
            public String Material { get; set; } = "Material Default";
            public bool Fill => Volume > 0;

            public void EnterData()
            {
                Console.WriteLine($"Volume: ");
                Volume = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Material: {Material}");
                Material = Console.ReadLine();
            }
            public void PrintData()
            {
                Console.WriteLine($"Volume: {Volume}");
                Console.WriteLine($"Material: {Material}");
                Console.WriteLine($"Fill: {Fill}");
            }

            public int GetVolume() { return Volume; }
            public void SetVolume(int vl) { Volume = vl; }

            public String GetMaterial() { return Material; }
            public void SetMaterial(String nm) { Material = nm; }

            public bool GetFill() { return Fill; }
        }
    }
}
