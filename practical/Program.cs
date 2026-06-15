namespace practical
{
    class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema("Route Cinema");
            cinema.OpenCinema();
            
            cinema.AddTicket(new StandardTicket("Inception", 120m, "A-5"));
            cinema.AddTicket(new VIPTicket("Avengers", 200m, true));
            cinema.AddTicket(new IMAXTicket("Dune", 180m, true));

            cinema.PrintAllTickets();

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine($"Total Tickets Created: {Ticket.TicketCounter}");
            Console.WriteLine($"Booking Ref 1: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Booking Ref 2: {BookingHelper.GenerateBookingReference()}\n");

            cinema.CloseCinema();
        }
    }
}


