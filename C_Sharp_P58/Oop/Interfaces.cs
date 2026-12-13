using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Oop
{
    internal class Interfaces
    {
        public void Run()
        {
            //IPublication[] publications = [
            //    new Post(){Content="Hello12"},
            //    new Post(){Content="Hello34"},
            //    new Message(){Text="Hi1"},
            //    new Post(){Content="Hello56"},
            //    new Message(){Text="Hi2"},
            //    new Message(){Text="Hi3"},

            //];

            //foreach (var publ in publications)
            //{
            //    if (publ is IPrintable prn)
            //    {
            //        prn.Print();
            //    }
            //}


        }
    }
    
   




    interface IPrintable
    {
        void Print();
    }

    interface IPublication { } // marker

    class Message: IPrintable, IPublication
    {
        public String Text { get; set; } = "";
        public void Print()
        {
            Console.WriteLine(Text);
        }
    }

    class Post : IPublication
    {
        public String Content { get; set; } = "";
    }
}

/* Інтерфейси в ООП - різновид абстрактних класів у яких
 * - є тільки методи (немає полів)
 * - всі методи відкриті (public)
 * - всі методи абстрактні (немає жодної реалізації)
 * (є інші означення терміну Інтерфейс, дане означення - з ООП)
 * У .NET є відхилення від класичного означення, зокрема,
 * в інтерфейсах можуть бути властивості (props), що означає
 * як наявність полів, так і імплементації
 * 
 * За призначенням інтерфейси поділяють на 
 * - інтерфейси-контракти: вимагають від класів реалізації
 *     певного набору методів через що об'єкти цих класів
 *     автоматично долучаються до певної групи (входити в 
 *     цикли, ресурсні блоки тощо)
 * - інтерфейси-маркери: позначають наявність у класів 
 *     (об'єктів) певної властивості. Такі інтерфейси можуть
 *     взагалі не мати методів, слугувати лише маркером.
 */
