using Combat;
using System;
using System.Collections.Generic;
using System.Text;

public class Guerrier : Combattant
{
    public Guerrier() : base(0)
    {
        this.pvmax = 200;
        this.pv = 200;
        this.pow = 50;
        this.role = 0;
    }

    public Guerrier(int etat) : base(etat)
    {
        this.pvmax = 200;
        this.pv = 200;
        this.pow = 50;
        this.role = 0;
    }

    public override void Type()
    {
        Type.Feu
    }
    public override void AttSpe(Combattant p)
    {
        Degats(p, (pow * 2));
        p.Etat(2);
        
    }
    public override void Role()
    {
        Console.WriteLine("[S] - ATTAQUE SPECIALE");
    }

    public override void AffSpe(Combattant p)
    {
        Console.Write(" a subit ");
        Console.Write(this.pow * 2);
        Console.WriteLine(" degats");
    }

    /*public override string? ToString()
    {
        return base.ToString() + " " + this.nom;
    }*/
}
