namespace OOP5
{
    internal class Cinema
    {
        public List<Ticket> Tickets { get; } = new List<Ticket>();

           
       public void AddTicket(Ticket ticket)
              {
                  Tickets.Add(ticket);
              }
       
              public void PrintAllTickets()
              {
                  foreach (var ticket in Tickets)
                  {
                      ticket.PrintDetails();
                  }
              }
       }
    }
