using AssignmentOOP1.contract;

namespace AssignmentOOP1;

public class StandardTicket : Ticket ,IPrintable ,IOperations
{
    public string SeatNumber { get; set; }
    public bool IsBooked { get; set; }

    public StandardTicket(string movieName , decimal Price , string seatNumber)
    :base( movieName , Price)
    {
        SeatNumber = seatNumber;
    }


    public override string ToString()
    {
        return base.ToString() + " "  +$"seatNumber: {SeatNumber}";
    }

    public void Print() => Console.WriteLine( ToString () + $"status {IsBooked} ");
    public bool Booking()
    {
        if (IsBooked)
            return false;

        IsBooked = true;
        return true;
    }

    public bool Cancellation()
    {
        if (!IsBooked)
            return false;
        
        IsBooked = false;
        return true;
    }
}