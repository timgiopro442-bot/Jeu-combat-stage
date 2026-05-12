using System;
using System.Collections.Generic;
using System.Text;

public class Mage : Combattant
{
    public Mage(int etat) : base(etat)
    {
        this.pvmax = 300;
        this.pv = 300;
        this.pow = 50;
        this.role = 1;
    }

    public override void AttSpe(Combattant p)
    {
        this.pv = this.pv + 50;
        
        if(this.pv>this.pvmax)
        {
            this.pv=this.pvmax;
        }

        p.Etat(2);
    }

    public override void Role()
    {
        Console.WriteLine("[S] - SOINS");
    }

    public override void AffSpe(Combattant p)
    {
        Console.Write(" s'est soigné de ");
        int P=50;
        Console.Write(P);
        Console.WriteLine(" PV");
    }

}
