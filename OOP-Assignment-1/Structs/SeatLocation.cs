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
        private char Row;
        private int Id;
        public string location;
        //private SeatLocation seatLocation;
        public SeatLocation(char _row, int _id)
        {
            Row = _row;
            Id = _id;
            location = $"{_row}{_id}";
        }
    }
}
