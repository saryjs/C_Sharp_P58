using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Basics
{
    internal class Operators
    {
        public void Run()
        {
            Console.WriteLine("Перевантаження операторів");

            Fraction a = new(1, 3);
            Fraction b = new(1, 5);
            Console.WriteLine($"{a} + {b} = {a+b}");
        }
    }

    internal class Fraction 
    {
        public int Numerator { get; set; }
        private int _denominator = 1;
        #region Denominator
        public int Denominator { 
            get => _denominator;
            set {
                if (value == 0)
                {
                    throw new DivideByZeroException("Denominator set to zero");
                }
                _denominator = value;
            }
        }
        #endregion Denominator
        public override string ToString() => $"({Numerator}/{Denominator})";

        public static Fraction operator +(Fraction f1, Fraction f2) => new () { 
                Numerator = f1.Numerator * f2.Denominator + f2.Numerator * f1.Denominator,
                Denominator = f1.Denominator * f2.Denominator
        };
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
    }
}

/*Перевантаження операторів
 * Оператори - специфічні форми методів, для яких діють окремі
 * синтаксичні правила, наприклад, замість a.Add(b) ------ a += b
 * Перевантаження оператора - створення відповідного методу-оператора,
 * яикй буде автоматично запускатись коли об'єкти даного класу
 * будуть зустрічатися в операторній формі
 * 
 */