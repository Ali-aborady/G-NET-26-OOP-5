using OOP5.interface_file;

namespace OOP5
{
    public static class BookingHelper
   
    {
        internal static void PrintAll(IPrintable[] tickets)
        {
            foreach (var ticket in tickets)
            {
                ticket.PrintDetails();
            }
        }
    }
}
