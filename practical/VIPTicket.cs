namespace practical;

public sealed class VIPTicket : Ticket
{
    public decimal ServiceFee { get; set; }

    public bool LoungeAccess { get; set; }

    public VIPTicket(string movie, decimal price, bool loungeAccess, decimal serviceFee = 50m) : base(movie, price)
    {
        ServiceFee = serviceFee;
        LoungeAccess = loungeAccess;
    }

    public override string ToString()
    {
        return base.ToString()
            +$"Service Vee = {ServiceFee}\n"
            +$"Lounge Access : {(LoungeAccess?"yes":"No")}\n";
    }
}