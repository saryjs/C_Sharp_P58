using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace C_Sharp_P58.Basics
{
    internal class Pract4
    {
        public void Run()
        {
            Task1();
        }
        private void Task1()
        {
            Employee e1 = new("Name1", 10000);
            Employee e2 = new("Name2", 12000);
            Employee e3 = new("Name3", 8500);
            Console.WriteLine("Normal: ");
            Console.WriteLine(e1);
            Console.WriteLine("+ Operator: ");
            e1 += 2500;
            Console.WriteLine(e1);
            Console.WriteLine("- Operator: ");
            e1 -= 4000;
            Console.WriteLine(e1);
            Console.WriteLine("== Operator");
            if (e1 == e3)
            {
                Console.WriteLine($"{e1} === {e3}");
            }
            else
            {
                Console.WriteLine($"{e1} =/= {e3}");
            }
            if (e1 == e2)
            {
                Console.WriteLine($"{e1} === {e2}");
            }
            else
            {
                if (e1 < e2) { Console.WriteLine($"{e1} < {e2}"); }
                if (e1 > e2) { Console.WriteLine($"{e1} > {e2}"); }
            }

            Employee e4 = new("Name4", 10000);
            Employee e5 = new("Name1", 8500);
            if (e1.Equals(e4)) Console.WriteLine($"{e1} & {e4} are the same");
            else { Console.WriteLine($"{e1} & {e4} are not the same"); };
            if (e1.Equals(e5)) Console.WriteLine($"{e1} & {e5} are the same");
            else { Console.WriteLine($"{e1} & {e5} are not the same"); };

        }
    }
    internal class Employee
    {
        public String Name { get; set; }
        public double Salary { get; set; }
        public override string ToString() => $"{Name}, ${Salary}";

        public Employee()
        {
            Name = "NA";
            Salary = 0;
        }
        public Employee(String name)
        {
            Name = name;
            Salary = 0;
        }
        public Employee(String name, int salary)
        {
            Name = name;
            Salary = salary;
        }

        public void operator +=(int n)
        {
            Salary += n;
        }
        public void operator -=(int n)
        {
            Salary -= n;
        }

        public static bool operator ==(Employee e1, Employee e2) => e1.Salary == e2.Salary;
        public static bool operator !=(Employee e1, Employee e2) => e1.Salary != e2.Salary;

        public static bool operator >(Employee e1, Employee e2) => e1.Salary > e2.Salary;
        public static bool operator <(Employee e1, Employee e2) => e1.Salary < e2.Salary;

        public override bool Equals(object? obj) => obj is Employee e && e.Name == Name && e.Salary == Salary; // pattern matching
    }
}

// https://materials.itstep.org/content/98176263-80fc-4914-9a38-ea6763d3a9ce/uk