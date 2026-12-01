using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW28_11
{
    internal class Hw7
    {
        public void Run()
        {
            Console.WriteLine("TASK  6");
            try
            {
                Censor();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"NullReferenceException: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"FormatException: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"OverflowException: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Finished");
            }
        }
        private void Censor() // To be, or not to be, that is the question, Whether 'tis nobler in the mind to suffer The slings and arrows of outrageous fortune, Or to take arms against a sea of troubles, And by opposing end them? To die: to sleep; No more; and by a sleep to say we end The heart-ache and the thousand natural shocks That flesh is heir to, 'tis a consummation Devoutly to be wish'd. To die, to sleep
        {
            String[] curses = { "die" };


            Console.WriteLine("Enter line: ");
            String? expr = Console.ReadLine();
            String[] words = expr.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                char ch = words[i][^1];
                if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z')) { }
                else
                {
                    words[i] = words[i].Remove(words[i].Length - 1);
                }
            }

            //print
            foreach (String i in words)
            {
                foreach (String j in curses)
                {
                    if (j == i)
                    {
                        //https://stackoverflow.com/questions/3754582/is-there-an-easy-way-to-return-a-string-repeated-x-number-of-times
                        String censorStr = new string('*', i.Length);
                        Console.WriteLine(censorStr);
                    }
                    else
                    {
                        Console.WriteLine(i);
                    }
                }
            }
        }
    }
}