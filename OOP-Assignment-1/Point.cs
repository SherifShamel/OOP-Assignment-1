using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_1
{
    internal struct Point
    {
        public int X;
        public int Y;
        public Point(int _x, int _y)
        {
            X = _x;
            Y = _y;
            //Console.WriteLine($"{_x}, {_y}");
        }
        public Point()
        {
            //Console.WriteLine("nothing");
        }
    }
}
