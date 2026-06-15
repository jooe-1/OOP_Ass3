namespace practical;

public class Ticket
{
    private string _movie;
    private decimal _price;
    private int _ticketId = 0;
    public static int TicketCounter = 0;
    //private Seat s;
    public string Movie
    {
        get => _movie;

        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _movie = value;
            
        }
    } // = movie;

    
    public decimal Price
    {
        get => _price;
        
        set
        {
            if (value > 0)
                _price = value;
            
        }
    }



    public int TicketId => _ticketId;

    public decimal PriceAfterTax => Price * 1.14m;
    

    public decimal CalcTotal(decimal taxPercent)
    {
        return Price + (Price * taxPercent / 100);
    }

    public void ApplyDiscount(ref decimal discountAmount)
    {
        if (discountAmount > 0 && discountAmount <= Price)
        {
            Price -= discountAmount; 
            discountAmount = 0;       
        }
    }

    public static int GetTotalTicketsSold() => TicketCounter;

    public Ticket(string movie, decimal price)
    {
        Movie = movie;
        Price = price;
        
        TicketCounter++;
        _ticketId = TicketCounter;
        
    }

    public override string ToString()
    {
        return  "\n====== Ticket Info ======" +
                $"\nMovie: {Movie}" +
                $"\nPrice: {Price:F2}" +
                $"\nTotal (14% tax): {CalcTotal(14):F2}\n";
    }

    public static Ticket ReadData()
    {
        Console.WriteLine("======");
        Console.Write("Enter Movie Name: ");
        string movie = Console.ReadLine();
    
        
        
        Console.Write("Enter Price: ");
        decimal price = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Enter Discount Amount: ");
        decimal discountAmount = Convert.ToDecimal(Console.ReadLine());
        decimal discountBefore = discountAmount; 
        Ticket t = new Ticket(movie, price);
        
        
        t.ApplyDiscount(ref discountAmount);

        Console.WriteLine(t);
        
        
        return t;
    }
}