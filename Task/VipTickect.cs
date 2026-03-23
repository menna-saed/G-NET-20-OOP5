using AssignmentOOP1.contract;

namespace AssignmentOOP1;

public class VipTickect : Ticket , IPrintable , IOperations
{
    public bool LoungeAccess  { get; set; }
    public decimal ServiceFee { get; set; }
    public bool IsBooked { get; set; }
    public VipTickect(string movieName , decimal Price , bool loungeAccess , decimal serviceFee)
    : base(movieName , Price+50m)
    {
        LoungeAccess = loungeAccess;
        ServiceFee = serviceFee;
    }


    override public string ToString()
    {
        return base.ToString() + $" Lounge Access: {LoungeAccess}, Service Fee: {ServiceFee}"; 
    }

    public void Print()=> Console.WriteLine(ToString());

    public VipTickect Clone()
    {
        return new VipTickect(MovieName, Price, LoungeAccess, ServiceFee);
    }
    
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