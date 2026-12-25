using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.HW25_12_1
{
    internal class Task
    {
        public void Run()
        {
            Task6();
        }

        public void Task1()
        {
            int num1 = 4;
            int num2 = 6;
            Console.WriteLine($"1: {num1} <-> 2: {num2}");
            Swap<int>(ref num1, ref num2);
            Console.WriteLine($"1: {num1} <-> 2: {num2}");
        }

        public void Task2()
        {
            Queue<int> q = new();

            q.Enqueue(3);
            q.Enqueue(4);
            q.Enqueue(2);
            q.Show();
            q.Dequeue();
            q.Dequeue();
            q.Dequeue();
        }

        public void Task3()
        {
            CircleQueue<int> cq = new(5);

            cq.Enqueue(6);
            cq.Enqueue(5);
            cq.Enqueue(4);
            cq.Enqueue(3);
            cq.Enqueue(2);
            cq.Enqueue(1);

            cq.Show();
        }

        public void Task4()
        {
            SingleLinkedList<string> list = new();

            list.Insert("hello world1");
            list.Insert("hellooo3");
            list.InsertFront("hi worl2");
            list.Show();
            Console.WriteLine();
            Console.WriteLine("Delete");
            list.Delete();
            list.Show();
            Console.WriteLine();
            Console.WriteLine("Delete Front");
            list.DeleteFront();
            list.Show();
        }

        public void Task5()
        {
            DoubleLinkedList<int> dll = new();
            dll.Insert(1);
            dll.InsertFront(2);
            dll.Insert(3);
            dll.Show();
            Console.WriteLine();
            Console.WriteLine("Delete");
            dll.Delete();
            dll.Show();
            Console.WriteLine();
            Console.WriteLine("Delete Front");
            dll.DeleteFront();
            dll.Show();
        }

        public void Task6()
        {
            FindMedian<int>([5, 2, 9, 1, 6]);
            FindMedian<int>([4, 1, 7, 9, 3, 8]);
            FindMedian<string>(["apple", "banana", "cherry", "date", "fig"]);
            FindMedian<string>(["apple", "banana", "cherry", "date"]);
        }

        public void FindMedian<T>(params T[] args) where T : IComparable<T>
        {
            if (args.Length == 0)
            {
                throw new ArgumentNullException("Empty argument");
            }
            if (args.Length == 1)
            {
                Console.WriteLine($"Median: {args[0]}");
                return;
            }

            bool swapped;
            do
            {
                swapped = false;
                for (int i = 0; i < args.Length - 1; i++)
                {
                    if (args[i].CompareTo(args[i + 1]) > 0)
                    {
                        (args[i], args[i + 1]) = (args[i + 1], args[i]);
                        swapped = true;
                    }
                }
            } while (swapped);

            if (args.Length % 2 != 0)
            {
                Console.WriteLine($"Median: {args[args.Length / 2]} (Odd size)");
                return;
            }
            else
            {
                if (args is int[] arr)
                {
                    float res = (arr[arr.Length / 2] + arr[(arr.Length / 2) - 1]) / 2.0f;
                    Console.WriteLine($"Median: {res} (Even size)");
                    return;
                }
                if (args is float[] flArr)
                {
                    float res = (flArr[flArr.Length / 2] + flArr[(flArr.Length / 2) - 1]) / 2.0f;
                    Console.WriteLine($"Median: {res} (Even size)");
                    return;
                }
                
            }
            Console.WriteLine($"Median: {args[(args.Length / 2) - 1]} (Even size)");
            return;
        }








        public void Swap<T>(ref T v1,ref T v2)
        {
            (v1, v2) = (v2, v1);
        }

        internal class Queue<T>
        {
            private List<T> queue = [];

            public int Count { get => queue.Count; }

            public void Enqueue(T element) { queue.Add(element); }
            public T? Dequeue()
            {
                if (Count == 0) throw new InvalidOperationException("Dequeuing empty queue");
                T first = queue.First();
                queue.Remove(first);
                return first;
            }
            public T Peek() => queue.First();

            public void Show()
            {
                foreach (var i in queue)
                {
                    Console.Write($"{i}, ");
                }
            }
        }
        internal class CircleQueue<T>
        {
            private T[] queue;

            public int Front { get; set; } = 0;
            public int Back { get; set; } = -1;
            public int Size { get; } = 5;

            public int Count { get; set; } = 0;

            public CircleQueue(int size)
            {
                Size = size;
                queue = new T[Size];
            }

            public void Enqueue(T element)
            {
                if (Count == Size)
                {
                    Console.WriteLine("Queue is full");
                    return;
                }
                Back = (Back + 1) % Size;
                queue[Back] = element;
                Count += 1;
            }
            public T? Dequeue()
            {
                if (Count == 0) throw new InvalidOperationException("Dequeuing empty queue");
                T first = queue[Front];
                Front = (Front + 1) % Size;
                Count -= 1;
                return first;
            }
            public T Peek() => queue[Front];

            public void Show()
            {
                foreach (var i in queue)
                {
                    Console.Write($"{i}, ");
                }
            }
        }

        internal class Node<T>
        {
            public T Data { get; set; }
            public Node<T>? Next { get; set; }

            public Node(T data, Node<T>? next = null)
            {
                Data = data;
                Next = next;
            }
        }
        internal class Node2<T>
        {
            public T Data { get; set; }
            public Node2<T>? Next { get; set; }
            public Node2<T>? Prev { get; set; }

            public Node2(T data, Node2<T>? next = null, Node2<T>? prev = null)
            {
                Data = data;
                Next = next;
                Prev = prev;
            }
        }
        internal class SingleLinkedList<T>
        {
            public Node<T>? Front { get; set; }
            public Node<T>? Back { get; set; }
            public int Count { get; set; }

            public void InsertFront(T element)
            {
                Node<T> node = new(element);

                if (Count == 0)
                {
                    Front = Back = node;
                }
                else
                {
                    node.Next = Front;
                    Front = node;
                }
                Count += 1;
            }
            public void Insert(T element)
            {
                Node<T> node = new(element);

                if (Count == 0)
                {
                    Front = Back = node;
                }
                else
                {
                    Back.Next = node;
                    Back = node;
                }
                Count += 1;
            }
            public T DeleteFront()
            {
                if (Count == 0)
                {
                    throw new Exception();
                }

                T data = Front.Data;
                Front = Front.Next;
                Count -= 1;

                if (Count == 0)
                {
                    Back = null;
                }

                return data;
            }
            public T Delete()
            {
                if (Count == 0)
                {
                    throw new Exception();
                }
                if (Count == 1)
                {
                    return DeleteFront();
                }

                Node<T> cur = Front;
                while(cur.Next != Back)
                {
                    cur = cur.Next;
                }

                T data = Back.Data;
                cur.Next = null;
                Back = cur;

                Count -= 1;

                if (Count == 0)
                {
                    Back = null;
                }

                return data;
            }

            public void Show()
            {
                Node<T>? cur = Front;
                while (cur.Next != null)
                {
                    Console.Write($"{cur.Data} <=> ");
                    cur = cur.Next;
                }
                Console.Write(cur.Data);
            }
        }
        internal class DoubleLinkedList<T>
        {
            public Node2<T>? Front { get; set; }
            public Node2<T>? Back { get; set; }
            public int Count { get; set; }

            public void InsertFront(T element)
            {
                Node2<T> node = new(element);

                if (Count == 0)
                {
                    Front = Back = node;
                }
                else
                {
                    node.Next = Front;
                    Front.Prev = node;
                    Front = node;
                }
                Count += 1;
            }
            public void Insert(T element)
            {
                Node2<T> node = new(element);

                if (Count == 0)
                {
                    Front = Back = node;
                }
                else
                {
                    Back.Next = node;
                    node.Prev = Back;
                    Back = node;
                }
                Count += 1;
            }
            public T DeleteFront()
            {
                if (Count == 0)
                {
                    throw new Exception();
                }

                T data = Front.Data;
                Front = Front.Next;
                Count -= 1;

                if (Count == 0)
                {
                    Back = null;
                }
                else
                {
                    Front.Prev = null;
                }

                return data;
            }
            public T Delete()
            {
                if (Count == 0)
                {
                    throw new Exception();
                }
                if (Count == 1)
                {
                    return DeleteFront();
                }

                T data = Back!.Data;
                Back = Back.Prev;
                Back!.Next = null;

                Count -= 1;

                return data;
            }

            public void Show()
            {
                Node2<T>? cur = Front;
                while (cur.Next != null)
                {
                    Console.Write($"{cur.Data} <=> ");
                    cur = cur.Next;
                }
                Console.Write(cur.Data);
            }
        }
    }
}
