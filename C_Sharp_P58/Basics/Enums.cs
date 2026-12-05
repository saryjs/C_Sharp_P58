using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Basics
{
    internal class Enums
    {
        public void Run()
        {
            MoveDirection md;
            md = MoveDirection.Left;
            switch (md)
            {
                case MoveDirection.Left:
                    break;
                case MoveDirection.Top:
                    break;
                case MoveDirection.Right:
                    break;
                case MoveDirection.Bottom:
                    break;
            }
            md = (MoveDirection)10;
        }

        internal enum MoveDirection
        {
            Left = 37,
            Top = 38,
            Right = 39,
            Bottom = 40
        }
    }
}
/*
* Переліки - типи даних зі встановленим
* переліком можливих значень.
*/