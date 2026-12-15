using C_Sharp_P58.Oop;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW14
{
    internal class Task
    {
        public void Run()
        {
            Game play = new();
            play.Start();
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
        private Players.Player pl2 = new Players.Ai('O');
        private Random rand = new();

        public void Start()
        {
            Players.Player curr = pl2;
            if (rand.Next(2) == 0)
            {
                curr = pl1;
            }

            brd.Show();
            Console.WriteLine($"Moves: {curr.GetPiece()}");

            while (true)
            {
                brd.Show();
                Console.WriteLine($"Moves: {curr.GetPiece}");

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
