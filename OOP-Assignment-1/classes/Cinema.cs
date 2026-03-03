using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_1.classes
{
    internal class Cinema
    {
        private int[] tickets = new int[20];
        public string[] movies;
        private int count;

        public int Count => count;
        //Allow User To get and set tickets by index
        //if the index is out of range, the getter returns null and the setter does nothing.


        #region getting movie by index
        public int this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];
                return -1;
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                {
                    if (tickets[index] == 0)
                        count++;
                    tickets[index] = value;
                }
                else
                {
                    Console.WriteLine("Index out of range");
                }
            }
        }
        #endregion

        #region getting movie by movie
        public string this[string movieName]
        {
            get
            {
                foreach (var movie in movies)
                {
                    if (movie == movieName)
                        return movieName;

                }
                return "Movie Not Found";

            }
        }
        #endregion

        //A method `AddTicket(Ticket t)` that adds a ticket to the first available (null) slot.
        //Returns true if added, false if the cinema is full.
        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == 0)
                {
                    tickets[i] = t.TicketId;
                    return true;
                }
            }
            return false;
        }
    }
}
