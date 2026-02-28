using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_1.Structs
{
    internal struct SeatLocation
    {
        public char Row;
        public int Id;
        string location;
        //private SeatLocation seatLocation;
        public SeatLocation(char _row, int _id)
        {
            location= $"{_row}{_id}";
        }
    }
}
