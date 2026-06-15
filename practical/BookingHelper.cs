namespace practical;

public class BookingHelper
{
    private static int _counter = 0;
    public static double CalcGroupDiscount(int numberOfTickets,
        double pricePerTicket)
    {
        double lastPrice = numberOfTickets * pricePerTicket;
        if (numberOfTickets >= 5)
        {
            return lastPrice * .9;
        }

        return lastPrice;
    }

    public static string GenerateBookingReference()
    {
        return $"BK-{++_counter}";
    }
}
