namespace practical;

public class Cinema
{
    private Ticket[] _tickets;
    private Projector _projector;
    
    public string CinemaName { get; set; }
    
    public Ticket this[string movieName]
    {
        get
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                
                if (_tickets[i] != null && _tickets[i].Movie.Equals(movieName, StringComparison.OrdinalIgnoreCase))
                {
                    return _tickets[i];
                }
            }

            return null; 
        }
    }

    public Ticket this[int index]
    {
        get
        {
            if (index >= _tickets.Length || index < 0)
                return null;
            return _tickets[index];
        }
        set
        {
            if (index < _tickets.Length && index >= 0)
                _tickets[index] = value;
        }
    }
    
    public Cinema()
    {
        _tickets = new Ticket[20];
        _projector = new Projector();
    }
    public Cinema(string cinemaName):this()
    {
        CinemaName = cinemaName;
    }
    public bool AddTicket(Ticket t)
    {
        int i ;
        for (i = 0; i < _tickets.Length; i++)
        {
            if (_tickets[i] == null)
            {
                _tickets[i] = t;
                return true;
            }
        }

        return false;
    }

    public void PrintAllTickets()
    {
        for (int i = 0; i < _tickets.Length; i++)
        {
            if (_tickets[i] != null)
            {
                Console.WriteLine(_tickets[i]);
            }
            
        }
    }

    public void OpenCinema()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        _projector.Start();
    }
    public void CloseCinema()
    {
        _projector.End();
        Console.WriteLine("========== Cinema Closed ==========");
    }
}
