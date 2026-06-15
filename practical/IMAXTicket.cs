namespace practical;

public sealed class IMAXTicket:Ticket
{
    public bool Is3D { get; set; }


    public IMAXTicket(string movie, decimal price, bool is3D) : base(movie, is3D ? price + 30:price)
    {
        Is3D = is3D;
    }

    public override string ToString()
    {
        return base.ToString()
            +$"Is 3D : {(Is3D?"yes":"no")}";
    }
}