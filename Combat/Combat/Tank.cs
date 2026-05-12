using System;
using System.Collections.Generic;
using System.Text;

public class Tank : Combattant
{
    public Tank() : base (0)
    {
        this.pvmax = 500;
        this.pv = 500;
        this.pow = 30;
        this.role = 2;
    }

    /*public override void AttSpe(Combattant p)
    {
        p.Etat(2);
    }

    public override void Role()
    {
        Console.WriteLine("[S] -  ---");
    }*/

    public override void AffSpe(Combattant p)
    {
        Console.WriteLine(" ne subit aucun degat...");
    }

}