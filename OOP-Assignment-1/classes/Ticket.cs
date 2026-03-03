using OOP_Assignment_1.Enums;
using OOP_Assignment_1.Structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_1.classes
{
    internal class Ticket
    {
        //public string MovieName;
        //public TicketType Type;
        //public SeatLocation Seat;
        //private double Price;
        private double total;
        static int ticketCounter = 0;


        public int TicketId { get; init; }

        public Ticket()
        {
            ticketCounter++;
            TicketId = ticketCounter;

        }
        public string MovieName
        {
            get { return MovieName; }
            set
            {
                if (MovieName == null || MovieName == "")
                    Console.WriteLine("Movie name cannot be null or empty");
                return;

            }
        }
        public Type Type { get; set; }
        public SeatLocation Seat { get; set; }
        public double Price
        {
            get { return Price; }
            set
            {
                if (Price < 0)
                    Console.WriteLine("Price cannot be negative");
                return;
            }
        }

        public double PriceAfterTax
        {
            get
            {
                return Price + (Price * 14 / 100);
            }
        }

        public int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        #region Old Code
        //public Ticket(string _movieName, TicketType _ticketType, SeatLocation _seatLocation, double _price)
        //{
        //    MovieName = _movieName;
        //    Type = _ticketType;
        //    Seat = _seatLocation;
        //    Price = _price;
        //}

        //public Ticket(string _movieName)
        //{
        //    MovieName = _movieName;
        //    Type = TicketType.Standard;
        //    Seat = new SeatLocation() { Row = 'A', Id = 1 };
        //    Price = 50;
        //}

        //public double CalcTotal(double taxPercent)
        //{
        //    total = Price + (Price * taxPercent / 100);
        //    return total;
        //}

        //public double ApplyDiscount(double discountAmount)
        //{
        //    if (discountAmount > 0 && discountAmount <= Price)
        //    {
        //        Price -= discountAmount;
        //        discountAmount = 0;
        //        return (double)Price;
        //    }
        //    else
        //    {
        //        Console.WriteLine("Invalid Discount amount");
        //        return (double)Price;
        //    }
        //}

        //public void PrintTicket()
        //{
        //    Console.WriteLine("==== Ticket Info ====");
        //    Console.WriteLine($"Movie => {MovieName}");
        //    Console.WriteLine($"Type => {Type}");
        //    Console.WriteLine($"Seat => {Seat}");
        //    Console.WriteLine($"Price => {Price}");
        //    Console.WriteLine($"Total (14% Tax) => {total}");

        //}

        #endregion

    }
}
