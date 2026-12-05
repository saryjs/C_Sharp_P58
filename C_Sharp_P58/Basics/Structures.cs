using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Basics
{
    internal class Structures
    {
        public void Run()
        {
            Console.WriteLine("Structures");
            PointS a = new() { X = 10, Y = 20 };
            PointS b = a; // structure - copying (2 different objects)
            Console.Write(a); // (10;20)
            Console.WriteLine(b); // (10;20)
            a.X = 30;
            Console.Write(a); // (30;20)
            Console.WriteLine(b); // (10;20)
            b.Y = 40;
            Console.Write(a);// (30;20)
            Console.WriteLine(b); // (10;40)
            //----------------------------------------------
            Console.WriteLine("Classes");
            PointC a2 = new() { X = 10, Y = 20 };
            PointC b2 = a2; // class - referenced (2 references on a single object)
            Console.Write(a2); // (10;20)
            Console.WriteLine(b2); // (10;20)
            a2.X = 30;
            Console.Write(a2);// (30;20)
            Console.WriteLine(b2); // (30;20)
            b2.Y = 40;
            Console.Write(a2);// (30;40)
            Console.WriteLine(b2); // (30;40)
        }
    }

    internal struct PointS 
    {
        public double X { get; set; }
        public double Y { get; set; }
        public override string ToString()
        {
            return $"({X};{Y})";
        }
    }
    internal class PointC 
    {
        public double X { get; set; }
        public double Y { get; set; }
        public override string ToString()
        {
            return $"({X};{Y})";
        }
    }
}

/* Структури - це базові типи для Value-об'єктів.
 * Об'єкти структур створюються у стеку (аналогічно локальним змінним)
 * Об'єкти класів - у "купі", у стеку зберігається лише посилання на них
 * Вираз new() для структур запускає їх конструктор в існуючому об'єкті
 * Вираз new() для класів запускає створення нового об'єкту
 * 
 * Складність виникає, коли структура є частиною класу
 * internal class PointC
 * { PointS p; }
 * Вирішується на рівні платформи шляхом упаковки/розпаковки ()
 *  при цьому створюється проміжний об'єкт з структурою, який поводиться як
 *  референсний тип, але за потреби роботи з ним, вилучається структура зі
 *  своєю поведінкою
 *  
 *  Інший способ перевести структури до референсних типів - Nullable або ?
 *  PointS - structure
 *  PointS? - reference (box)
 *  Nullable<PointS>
 */