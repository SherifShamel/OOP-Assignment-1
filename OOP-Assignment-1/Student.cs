using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_1
{
    internal class Student
    {
        private int Id;
            public string Name;

        public void logData( int _id, string _name)
        {
            Console.WriteLine($"Name: {_name}, Id: {_id}");
        }
    }
}
