using OOP5.interface_file;
using System.Buffers;
using System.Security.Principal;

namespace OOP5
{
    public class Ticket : IPrintable, IBookable , ICloneable
    {
        
        public string MovieName { get; set; }
        public string TicketType { get; set; }
        public bool IsBooked { get; private set; }
        public void Book()
        {
            if (IsBooked)
            {
                Console.WriteLine("Ticket already booked!");
            }
            else
            {
                IsBooked = true;
                Console.WriteLine("Ticket booked successfully!");
            }
        }

        public void Cancel()
        {
            if (!IsBooked)
            {
                Console.WriteLine("Ticket is not booked yet!");
            }
            else
            {
                IsBooked = false;
                Console.WriteLine("Ticket cancelled successfully!");
            }
        }

        public void PrintDetails()
        {
            Console.WriteLine($"Movie: {MovieName} | Type: {TicketType} | Booked: {IsBooked}");
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
