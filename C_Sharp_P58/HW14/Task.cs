using C_Sharp_P58.Oop;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Xml.Linq;

namespace C_Sharp_P58.HW14
{
    internal class Task
    {
        public void Run()
        {
            Task6();
        }

        public void Task1_2()
        {
            Game play = new();
            play.Start();
        }

        public void Task3_4()
        {
            Console.Write("Enter text to encode: ");
            String inp = Console.ReadLine();
            Morse.Message msg = new();
            String res = msg.ToMorse(inp);

            Console.WriteLine(res);

            Console.Write("Enter text to decode: ");
            String inp2 = Console.ReadLine();
            Morse.Message msg2 = new();
            String res2 = msg2.ToText(inp2);

            Console.WriteLine(res2);
        }

        public void Task5()
        {
            Library.Books newBook = new("Book1", "John", "Genre");
            Library.Members newMember = new("Member1", "123.321");

            Console.WriteLine(newBook.ToString());
            Console.WriteLine(newMember.ToString());
        }

        public void Task6()
        {
            TODO.Task[] tasks =
            {
                new("TASK1", "DESC1", TODO.TaskStatus.NotStarted),
                new("TASK2", "DESC2", TODO.TaskStatus.InProgress),
                new("TASK3", "DESC3", TODO.TaskStatus.Completed),
                new("TASK4", "DESC4", TODO.TaskStatus.Deferred)
            };

            Console.WriteLine("Tasks: ");
            foreach (var task in tasks)
            {
                Console.WriteLine(task);
            }

            Console.WriteLine("Change task1 status to complete");
            tasks[0].ChangeStatus(TODO.TaskStatus.Completed);
            Console.WriteLine("Print by status");
            foreach (var task in tasks)
            {
                task.PrintByStatus(TODO.TaskStatus.Completed);
            }
        }
    }

    namespace TODO
    {
        public enum TaskStatus
        {
            NotStarted,
            InProgress,
            Completed,
            Deferred
        }

        public class Task
        {
            public String Title { get; set; }
            public String Desc { get; set; }
            public TaskStatus Status { get; set; }

            public Task(String title, String desc, TaskStatus status)
            {
                Title = title;
                Desc = desc;
                Status = status;
            }
            public void ChangeStatus(TaskStatus status)
            {
                Status = status;
            }

            public void PrintByStatus(TaskStatus status)
            {
                if (Status == status)
                {
                    Console.WriteLine($"({Status}) '{Title}' - {Desc}");
                }
            }

            public override string ToString()
            {
                return $"({Status}) '{Title}' - {Desc}";
            }
        }
    }

    namespace Library
    { 
        public class Books
        {
            public String Name { get; set; }
            public String Author { get ; set; }
            public String Genre { get ; set; }

            public void SetName(String txt) { Name = txt; }
            public void SetAuthor(String txt) { Author = txt; }
            public void SetGenre(String txt) { Genre = txt; }

            public Books(String name, String auth, String gen)
            {
                Name = name;
                Author = auth;
                Genre = gen;
            }

            public override string ToString()
            {
                return $"'{Name}' Written by {Author} ({Genre})";
            }
        }
        public class Members
        {
            public String Name { get ; set; }
            public String Ticket { get ; set; }

            public void SetName(String txt) { Name = txt; }
            public void SetTicket(String txt) { Ticket = txt; }

            public Members(String name, String ticket)
            {
                Name = name;
                Ticket = ticket;
            }
            public override string ToString()
            {
                return $"{Name}, Ticket: {Ticket}";
            }
        }
        public class Operations
        {
            public String TakenName { get ; set; }
            public String DateToReturn { get ; set; }

            public void SetTakenName(String txt) { TakenName = txt; }
            public void SetDateToReturn(String txt) { DateToReturn = txt; }

            public Operations(String name, String date)
            {
                TakenName = name;
                DateToReturn = date;
            }
            public override string ToString()
            {
                return $"{TakenName}, Return by: {DateToReturn}";
            }
        }
    }


    namespace Morse
    {
        public class Message
        {
            public String Text { get => Text; set; }
            public void SetText(String data) { Text = data; }

            private char[] symb =
            {
                'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'
            };

            private String[] code =
            {
                ".-","-...", "-.-.", "-..",".", "..-.", "--.","....", "..",".---", "-.-",  ".-..", "--", "-.", "---", ".--.", "--.-", ".-.","...","-","..-",  "...-", ".--",  "-..-", "-.--", "--.."
            };

            public String ToMorse(String text)
            {
                StringBuilder sb = new();
                String up = text.ToUpper();
                foreach (char ch in up)
                {
                    int i = System.Array.IndexOf(symb, ch); // ? без систем не хочет
                    sb.Append(code[i] + " ");
                }

                return sb.ToString();
            }
            public String ToText(String text)
            {
                StringBuilder sb = new();
                String[] parts = text.Split(' ');
                foreach (String ch in parts)
                {
                    int i = System.Array.IndexOf(code, ch); // ? без систем не хочет
                    sb.Append(symb[i] + " ");
                }

                return sb.ToString();
            }
        }
    }

    public class Board
    {
        char[] cells = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        public void Show()
        {
            Console.Clear();
            Console.WriteLine($"{cells[0]} - {cells[1]} - {cells[2]}");
            Console.WriteLine("_________");
            Console.WriteLine($"{cells[3]} - {cells[4]} - {cells[5]}");
            Console.WriteLine("_________");
            Console.WriteLine($"{cells[6]} - {cells[7]} - {cells[8]}");
        }

        public bool IsValid(int pos)
        {
            if(pos >= 1 && pos <= 9 && cells[pos - 1] != 'X' && cells[pos - 1] != 'O')
            {
                return true;
            }
            return false;
        }

        public void PlaceCh(int pos, char ch)
        {
            cells[pos - 1] = ch;
        }

        public int[] FreeCells()
        {
            int[] res = [];
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i] != 'X' && cells[i] != 'O')
                {
                    res = [.. res, (i + 1)];
                }
            }
            return res;
        }

        public bool IsWin(char ch)
        {
            int[,] wins =
            {
                {0,1,2 }, {3,4,5}, {6,7,8},     {0,3,6}, {1,4,7}, {2,5,8},       {0,4,8}, {2,4,6}
            };

            for (int i = 0; i < wins.GetLength(0); i++)
            {
                if (cells[wins[i, 0]] == ch &&
                    cells[wins[i, 1]] == ch &&
                    cells[wins[i, 2]] == ch
                    )
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsFull()
        {
            if (FreeCells().Length == 0)
            {
                return true;
            }
            return false;
        }
    }
    
    namespace Players
    {
        public class Player
        {
            public char Piece { get; set; }


            public Player(char piece)
            {
                Piece = piece;
            }
            public char GetPiece() => Piece;

            public virtual int Move(Board board)
            {
                while (true)
                {
                    Console.Write("Enter position: ");
                    int cur = Convert.ToInt32(Console.ReadLine());
                    if (board.IsValid(cur))
                    {
                        return cur;
                    }
                    else { Console.WriteLine("Wrong option, try again"); }
                }
            }
        }
        public class Ai : Player
        {
            private Random rnd = new();

            public Ai(char piece) : base(piece)
            {

            }
            override public int Move(Board board)
            {
                var free = board.FreeCells();
                int i = rnd.Next(free.Count());
                return free[i];
            }
        }
    }

    internal class Game
    {
        private Board brd = new();
        private Players.Player pl1 = new('X');
        private Players.Player pl2;
        private Random rand = new();

        public void Start()
        {
            Console.WriteLine("1. Vs ai");
            Console.WriteLine("2. Vs player");
            Console.Write("Selected: ");

            String cho = Console.ReadLine();
            if (cho == "1")
            {
                pl2 = new Players.Ai('O');
            }
            else if (cho == "2")
            {
                pl2 = new Players.Player('O');
            }

            Players.Player curr = pl2;
            if (rand.Next(2) == 0)
            {
                curr = pl1;
            }

            while (true)
            {
                brd.Show();
                Console.WriteLine($"Moves: {curr.GetPiece()}");

                int pos = curr.Move(brd);
                brd.PlaceCh(pos, curr.GetPiece());
                if (brd.IsWin(curr.GetPiece()))
                {
                    brd.Show();
                    Console.WriteLine($"{curr.GetPiece()} wins");
                    break;
                }
                if (brd.IsFull())
                {
                    brd.Show();
                    Console.WriteLine("Board is full");
                    break;
                }

                if (curr == pl1)
                {
                    curr = pl2;
                }
                else
                {
                    curr = pl1;
                }
            }
        }
    }
}
