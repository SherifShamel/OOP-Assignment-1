using OOP_Assignment_1.classes;
using OOP_Assignment_1.Enums;
using OOP_Assignment_1.Structs;

namespace OOP_Assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 
            #region Q1
            //Class vs Struct
            // Class is a reference type. Struct is a value type.

            //EXP:
            //Point p1 = new Point(10, 20);
            //Point p2 = p1;
            //Console.WriteLine($"{p1.X} - {p2.X}");
            //Console.WriteLine("============");
            //p2.X = 1000;
            //Console.WriteLine($"{p1.X} - {p2.X}"); => in this case, two different objects. Editing will not affect the other.
            //because they are value type.
            // Class is heavier that struct and more complicated.
            //Meanwhile editing in the class will affect both, because it is reference type

            //In Struct, can't remove the default constructor. In class can replace it with another one.
            // In initialization, struct can't be null (value type), Class can be null (reference type.)

            //Struct doesn't support inheritance, class does. 
            #endregion

            #region Q2
            //Private access modifier: only accessible within the class.
            //exp:
            //Student s1 = new Student();
            //s1.logData(1, "Sheko"); // can't see the Id because it is private.
            //Console.WriteLine(s1.Name); // but can see logData() and Name because it is public.
            #endregion

            #region Q3
            //creating new class library
            // 1- new project.
            // 2- class library project.
            #endregion

            #region Q4
            //We Use class Libraries to use it in different projects.
            // a group of developers use it in their projects to reduce time, instead of repeating the code from scratch.
            #endregion


            #endregion

            #region Part 2 - Movie Ticket Booking System
            //1. Will represent the ticket type as Enum.
            //2. will represent the seat as a struct

            //Read the ticket data from the user.


            //Ticket t1 = new Ticket("Inception", TicketType.IMAX, location1, 250);

            //getting Movie Name From User With Validation.
            string movieName;
            do
            {
                Console.WriteLine("Enter Movie Name");
                movieName = Console.ReadLine();
            } while (movieName == "");

            //Getting Ticket Type From User With Validation.
            TicketType ticketType;
            bool isparsed;
            do
            {
                Console.WriteLine("Ticket Type, Ex(0=Standard, 1= VIP, or 2=IMAX)");
                isparsed = TicketType.TryParse(Console.ReadLine(), out ticketType);

            } while (!isparsed || ticketType != (TicketType)1 && ticketType != (TicketType)2 && ticketType != (TicketType)3);

            switch (ticketType)
            {
                case (TicketType)0:
                    Console.WriteLine(TicketType.Standard);
                    break;

                case (TicketType)1:
                    Console.WriteLine(ticketType = TicketType.VIP);
                    break;

                case (TicketType)2:
                    Console.WriteLine(ticketType = TicketType.IMAX);
                    break;

                default:
                    break;
            }

            //getting Seat Location
            //getting seat Number.
            int seatNumber;
            do
            {
                Console.WriteLine("Enter Seat Number from 1 to 100");
                isparsed = int.TryParse(Console.ReadLine(), out seatNumber);

            } while (!isparsed || seatNumber > 100 || seatNumber <= 0);
            //getting seat location.
            char seatRow;
            do
            {
                Console.WriteLine("Enter Seat Row (A, B, C, And D.)");
                isparsed = char.TryParse(Console.ReadLine(), out seatRow);

            } while (!isparsed || seatRow != 'A' && seatRow != 'B' & seatRow != 'C' && seatRow != 'D');


            //Getting Price
            double price;
            do
            {
                Console.WriteLine("Enter Price");
                isparsed = double.TryParse(Console.ReadLine(), out price);
            } while (!isparsed || price <= 50);

            SeatLocation seat = new SeatLocation(seatRow, seatNumber);
            Ticket t2 = new Ticket(movieName, ticketType, seat, price); // can't concatenate the seat.

            t2.CalcTotal(14);
            t2.PrintTicket();
            #endregion
        }
    }
}
