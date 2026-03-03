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
            //string movieName;
            //do
            //{
            //    Console.WriteLine("Enter Movie Name");
            //    movieName = Console.ReadLine();
            //} while (movieName == "");

            //Getting Ticket Type From User With Validation.
            //TicketType ticketType;
            //bool isparsed;
            //do
            //{
            //    Console.WriteLine("Ticket Type, Ex(0=Standard, 1= VIP, or 2=IMAX)");
            //    isparsed = TicketType.TryParse(Console.ReadLine(), out ticketType);

            //} while (!isparsed || ticketType != (TicketType)1 && ticketType != (TicketType)2 && ticketType != (TicketType)3);

            //switch (ticketType)
            //{
            //    case (TicketType)0:
            //        Console.WriteLine(TicketType.Standard);
            //        break;

            //    case (TicketType)1:
            //        Console.WriteLine(ticketType = TicketType.VIP);
            //        break;

            //    case (TicketType)2:
            //        Console.WriteLine(ticketType = TicketType.IMAX);
            //        break;

            //    default:
            //        break;
            //}

            //getting Seat Location
            //getting seat Number.
            //int seatNumber;
            //do
            //{
            //    Console.WriteLine("Enter Seat Number from 1 to 100");
            //    isparsed = int.TryParse(Console.ReadLine(), out seatNumber);

            //} while (!isparsed || seatNumber > 100 || seatNumber <= 0);
            ////getting seat location.
            //char seatRow;
            //do
            //{
            //    Console.WriteLine("Enter Seat Row (A, B, C, And D.)");
            //    isparsed = char.TryParse(Console.ReadLine(), out seatRow);

            //} while (!isparsed || seatRow != 'A' && seatRow != 'B' & seatRow != 'C' && seatRow != 'D');


            ////Getting Price
            //double price;
            //do
            //{
            //    Console.WriteLine("Enter Price");
            //    isparsed = double.TryParse(Console.ReadLine(), out price);
            //} while (!isparsed || price <= 50);

            //SeatLocation seat = new SeatLocation(seatRow, seatNumber);
            //Ticket t2 = new Ticket(movieName, ticketType, seat, price); // can't concatenate the seat.

            //t2.CalcTotal(14);
            //t2.PrintTicket();
            #endregion



            #region Assignment03 Part1
            #region Q1
            //a. 1.The balance is public, which allows direct access and modification from outside.
            //   2.the amount can be negative without any rules.

            //b.I would fix this by making the balance private. And change the balance through a public method
            //that checks if the amount is negative before updating the balance.
            //BankAccount account = new BankAccount();
            //account.Balance = 5000;
            //account. // here I can't see the amount.
            //account.withdraw(1000);

            //c. exposing field public in a class can lead to consequences.
            // Anyone can change the balance without any restrictions.
            #endregion

            #region Q2
            //field is a direct data storage. No Validation, and breaks incapsulation.
            // property is controlled access to a field. It allows you to add validation logic when setting a value,
            // and it can also provide read-only or write-only access to the underlying data. And Enforces Encapsulation.

            //the property can contain logic yes.
            // ex:
            //BankAccount bank = new BankAccount();
            //bank.dateOfBirth = 1999;
            //Console.WriteLine(bank.DateOfBirth) ; // will result an error => read only property
            #endregion

            #region Q3
            //`this[int index]` is called indexer.
            //we use indexers to allow objects to be indexed like arrays.
            //It provides a way to access elements in a collection or class using an index.

            //b. register[10] = "ali", will result an error because there are no any limit validations.
            //to make it safet, we set rule to check if the index is within the valid range before assigning a value to it.

            //c. a class can have multiple indexers.
            //TodoList list = new(3);
            //list[0] = "Task 1";
            //list[1] = "Task 2";
            //list[2] = "Task 3";

            //list.taskNames = ["Task1", "Task2", "Task3"];

            //Console.WriteLine(list[0]);
            //Console.WriteLine(list[1]);
            //Console.WriteLine(list["Task3"]);
            #endregion

            #region Q4
            //a. static totalOrders, means that totalOrders is accessible at the class level,
            //and the field is shared accross all the application.
            //and can call it without making a new object from the class.

            //b. static function can't access non-static class member, because the class member needs an instance of the class.
            // and the static function doesn't need the object to be called.
            // => I can call a static function without making an object from the class, but I can't call a non-static function without making an object from the class.

            #endregion
            #endregion

            #region Assignment03 New Cinema System.
            string movieName = "";
            TicketType t = new TicketType();
            SeatLocation seatLocation;
            char seatRow = 'a';
            int seatNumber = 0;
            double price = 0;
            bool isParsed;
            Console.WriteLine("=============");
            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"Enter Data For Ticket {i}: ");
                do
                {
                    Console.Write("Enter Movie Name: ");
                    movieName = Console.ReadLine();
                } while (movieName == null || movieName == "");


                do
                {
                    Console.Write("Enter Ticket Type: 0-Standard, 1-VIP, 2-IMAX: ");
                    isParsed = TicketType.TryParse(Console.ReadLine(), out t);
                } while (!isParsed || t < 0 || t > (TicketType)2);

                do
                {
                    Console.Write(" Enter Seat Row: A-Z: ");
                    isParsed = char.TryParse(Console.ReadLine(), out seatRow);

                } while (!isParsed);

                do
                {
                    Console.Write(" Enter Seat Number: ");
                    isParsed = int.TryParse(Console.ReadLine(), out seatNumber);

                } while (!isParsed || seatNumber < 1);

                do
                {
                    Console.Write("Price: ");
                    isParsed = double.TryParse(Console.ReadLine(), out price);

                } while (!isParsed || price < 50);

                seatLocation = new SeatLocation(seatRow, seatNumber);
                Console.WriteLine("--------------------");
                Console.WriteLine($"Ticket #{i + 1} => Movie: {movieName} | Ticket Type: {t} | Seat Location: {seatLocation.location} | Price: {price}");
                Ticket t1 = new Ticket();
                Console.WriteLine("--------------------");
            }
            //at this point. I don't know what to do next..
            #endregion
        }
    }
}
