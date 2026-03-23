using AssignmentOOP1.contract;

namespace AssignmentOOP1;

public class ImaxTickect : Ticket , IPrintable
{
    public bool Is3D  { get; set; }




    public ImaxTickect(string movieName , decimal Price , bool is3D )
        :base(movieName ,  is3D ? Price + 30m : Price )

    {
        Is3D = is3D;
    }
    
    public override string ToString()
    {
        return base.ToString() +
               $", Type: IMAX, 3D: {Is3D}";
    }

    public void Print() => Console.WriteLine(ToString());
}

