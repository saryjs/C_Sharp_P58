using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Delegates
    {
        //   тип повернення
        //         |  назва делегату
        //         |        |  перелік параметрів                                    
        //         |        |    |                                 
        delegate void EmptyMethod();

        public void Run()
        {
            Console.WriteLine("Делегати");
            Execute(PrintHello); // void of PrintHello matches void of EmptyMethod
            //  окрім постійних методів делегатом
            // може бути анонімний метод (лямбда)
            Execute(PrintHello, () => Console.WriteLine("Anonymous method"));

            Console.WriteLine("=-_-=-_-=-_-=-_-=| Strategy |=-_-=-_-=-_-=-_-=");
            var (bestIndex, res) = BestStrategy(
                [1, 2, 3, 4, 5, 3, 2, 1], 
                [
                    MeanArithmetic,
                    MeanHarmonic,
                    (data) => data.Sum(),

                ]);

            Console.WriteLine("Index of best strategy: " + bestIndex + " result: " + res);
        }

        private void PrintHello()
        {
            Console.WriteLine("Hello");
        }

        private void Execute(params EmptyMethod[] actions)
        {
            foreach (var action in actions)
            {
                action(); // or action.Invoke();
            }
        }

        delegate double Strategy(int[] data);

        private (int, double) BestStrategy(int[] data, params Strategy[] strategies)
        {
            int n = 0;
            double res = strategies[0](data);
            for (int i = 1; i < strategies.Length; i++)
            {
                double r = strategies[i](data);
                if(r > res)
                {
                    res = r;
                    n = i;
                }
            }
            return (n, res);
        }
        private double MeanArithmetic(int[] data) => (double) data.Sum() / data.Length;
        private double MeanHarmonic(int[] data) => data.Length / data.Select(x => 1.0 / x).Sum();
    }
}

/* Делегати
 *  - типізація методів
 *  оголошення делегату задає назву типу,
 *  який відповідає за сигнатуру методів:
 *  які результати повертаються 
 *  та які параметри приймаються
 *  
 *  Патерн "Стратегія" - вибір найкращої
 *  стратегії з наявних за певним критерієм,
 *  наприклад, за найбільшим результатом
 *  
 */
