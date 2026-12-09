using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW9_12
{
    internal class Task
    {
        public void Run()
        {
            Task5();
        }
        private void Task1()
        {
            Console.WriteLine("1. Base10 > Base2");
            Console.WriteLine("2. Base2 > Base1");
            Console.Write("Choose mode: ");
            String choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Enter line of text: ");
                        String? line = Console.ReadLine();
                        if (line == null)
                        {
                            throw new NullReferenceException("Null got as ReadLine");
                        }
                        if (line.Length == 0)
                        {
                            throw new FormatException("Emptry string converstion");
                        }
                        long res = 0;
                        foreach (char ch in line)
                        {
                            int digit = (int)(ch - '0');
                            if (digit < 0 || digit > 1)
                            {
                                throw new FormatException($"Digit not 0/1 '{ch}' (code {(int)ch}) detected");
                            }
                            res = (res * 2) + digit;
                            if (res > int.MaxValue)
                            {
                                throw new OverflowException("Integer overflow");
                            }
                        }
                        Console.WriteLine($"Converted: {res}");
                        break;
                    case "2":
                        Console.WriteLine("Enter line of text: ");
                        line = Console.ReadLine();
                        if (line == null)
                        {
                            throw new NullReferenceException("Null got as ReadLine");
                        }
                        if (line.Length == 0)
                        {
                            throw new FormatException("Emptry string converstion");
                        }
                        res = 0;
                        foreach (char ch in line)
                        {
                            int digit = (int)(ch - '0');
                            if (digit < 0 || digit > 9)
                            {
                                throw new FormatException($"Non-digit symbol '{ch}' (code {(int)ch}) detected");
                            }
                            res = (res * 10) + digit;
                            if (res > int.MaxValue)
                            {
                                throw new OverflowException("Integer overflow");
                            }
                        }
                        Console.WriteLine($"Converted: {Convert.ToString(res, 2)}");
                        break;
                    default:
                        break;
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"ArgumentException: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"OverflowException: {ex.Message}");
            }

            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Execution error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Undefined Exception: {ex.Message}");
            }
            finally { }
        }

        private void Task2()
        {
            Console.Write("Enter number as word: ");
            String? line = Console.ReadLine();

            if (line == null)
            {
                throw new NullReferenceException("Input is null");
            }

            line = line.ToLower();

            if (line == "zero")
            {
                Console.WriteLine("0");
            }
            else if (line == "one")
            {
                Console.WriteLine("1");
            }
            else if (line == "two")
            {
                Console.WriteLine("2");
            }
            else if (line == "three")
            {
                Console.WriteLine("3");
            }
            else if (line == "four")
            {
                Console.WriteLine("4");
            }
            else if (line == "five")
            {
                Console.WriteLine("5");
            }
            else if (line == "six")
            {
                Console.WriteLine("6");
            }
            else if (line == "seven")
            {
                Console.WriteLine("7");
            }
            else if (line == "eight")
            {
                Console.WriteLine("8");
            }
            else if (line == "nine")
            {
                Console.WriteLine("9");
            }
            else
            {
                Console.WriteLine("Such number wasnt found");
            }
        }

        private void Task3()
        {
            Passport pass = new();
            try { pass.EnterData(); }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Undefined Exception: {ex.Message}");
            }
            finally { }
        }
        public class Passport()
        {
            public long id { get; set; } = 0;
            public String fullName { get; set; } = "Lastname Firstname Surname";
            public String dateRecieved { get; set; } = "01.01.1970";

            public void EnterData()
            {
                Console.Write("Id: ");
                id = Convert.ToInt32(Console.ReadLine());
                if (id <= 0)
                {
                    throw new ArgumentOutOfRangeException("Id equal or less than 0");
                }
                Console.Write("Full name: ");
                fullName = Console.ReadLine();
                Console.Write("Date recieved (dd.mm.year): ");
                dateRecieved = Console.ReadLine();
            }

            public void PrintData()
            {
                Console.WriteLine($"Id: {id}");
                Console.WriteLine($"Full name: {fullName}");
                Console.WriteLine($"Date recieved: {dateRecieved}");
            }

            public long GetId() { return id; }
            public void SetId(long i) { id = i; }

            public String GetFullName() { return fullName; }
            public void SetFullName(String i) { fullName = i; }

            public String GetDateRecieved() { return dateRecieved; }
            public void SetDateRecieved(String i) { dateRecieved = i; }
        }

        private bool Task4()
        {
            Console.WriteLine("Enter math: ");
            String? line = Console.ReadLine();

            if (line == null)
            {
                throw new NullReferenceException("Line is null");
            }

            String[] operators = { "<=", ">=", "<", ">", "==", "!=" };

            String oper = "";

            foreach (String i in operators)
            {
                if (line.Contains(i))
                {
                    oper = i;
                    break;
                }
            }
            if (oper == "")
            {
                throw new FormatException("No operator");
            }

            String[] split = line.Split(oper);

            long L = long.Parse(split[0]);
            long R = long.Parse(split[1]);

            switch (oper)
            {
                case "<":
                    if (L < R) return true;
                    else return false;
                    break;
                case ">":
                    if (L > R) return true;
                    else return false;
                    break;
                case "<=":
                    if (L <= R) return true;
                    else return false;
                    break;
                case ">=":
                    if (L >= R) return true;
                    else return false;
                    break;
                case "==":
                    if (L == R) return true;
                    else return false;
                    break;
                case "!=":
                    if (L != R) return true;
                    else return false;
                    break;
                default:
                    return false;
                    break;
            }
        }

        private void Task5()
        {
            BankAccount acc = new();
            acc.PrintData();
            Console.WriteLine("Deposit: ");
            long i = Convert.ToInt32(Console.ReadLine());
            acc.DepositBalance(i);
            acc.PrintData();
            Console.WriteLine("Withdraw: ");
            long b = Convert.ToInt32(Console.ReadLine());
            acc.WithdrawBalance(b);
            acc.PrintData();
        }
        public class BankAccount()
        {
            public long balance { get; set; } = 0;
            public void EnterData()
            {
                Console.Write("Deposit money: ");
                long x = Convert.ToInt32(Console.ReadLine());
                if (x <= 0)
                {
                    throw new ArgumentOutOfRangeException("Tried to deposit nothing");
                }
                balance = x;
            }

            public void PrintData()
            {
                Console.WriteLine($"Balance: {balance}");
            }

            public long GetBalance() { return balance; }
            public void WithdrawBalance(long i) 
            { 
                if (i > balance)
                {
                    throw new ArgumentOutOfRangeException("Withdrawing more than available");
                }
                balance -= i;
            }
            public void DepositBalance(long i) 
            { 
                balance += i;
            }
        }
    }
}

/*
Створіть додаток "Калькулятор" для переведення числа з однієї системи числення в іншу.
Користувач за допомогою меню вибирає напрямок переведення. Наприклад, з десяткової в двійкову.
Після вибору напрямку, користувач вводить число у вихідній системі числення.
Додаток має перевести число в потрібну систему.
Передбачити випадок виходу за межі діапазону, 
що визначається типом int, неправильне введення.

Користувач вводить словами цифру від 0 до 9.
Додаток має перевести слово в цифру.
Наприклад, якщо користувач ввів five,
додаток має вивести на екран 5.

Створіть клас "Закордонний паспорт".
Вам необхідно зберігати інформацію про номер паспорта,
ПІБ власника, дату видачі тощо.
Передбачити механізми для ініціалізації полів класу.
Якщо значення для ініціалізації неправильне,
генеруйте виняток.

Користувач вводить у рядок із клавіатури логічний вираз.
Наприклад, 3>2 або 7<3.
Програма повинна порахувати результат введеного виразу і дати результат true або false.
У рядку можуть бути тільки цілі числа й оператори:
<, >, <= , >=, ==, !=. 
Для опрацювання помилок введення використовуйте механізм винятків.

Створіть клас "Банківський акаунт".
Реалізуйте методи для відкриття рахунку з певним балансом,
внесення та зняття коштів.
Додайте перевірку на нестачу коштів під час
спроби зняття та викид винятків у разі некоректних операцій.
 */