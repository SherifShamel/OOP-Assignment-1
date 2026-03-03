using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_1.classes
{
    internal static class BookingHelper
    {
        private static int counter = 0;

        static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            if (numberOfTickets >= 5)
                return pricePerTicket + (pricePerTicket * 10 / 100);
            return pricePerTicket * numberOfTickets;
        }

        static string GenerateBookingReference()
        {
            return $"BK-{counter++}";
        }

    }
}
