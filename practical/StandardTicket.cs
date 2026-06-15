namespace practical;

public sealed class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }
    public StandardTicket(string movie, decimal price, string seatNumber):base(movie,price)
    {
        SeatNumber = seatNumber;
    }

    public override string ToString()
    {
        return base.ToString()
            +$"Seat number : {SeatNumber}";
    }
}