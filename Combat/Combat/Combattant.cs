using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;


public class Combattant
{
    protected string nom;
    protected int pvmax;
    protected int pv;
    protected int pow;
    protected int etat;
    protected Role role;
    protected int tour;
    
    public Combattant(int etat)
    {
        this.etat = etat;
    }

    public void Setnom(string s)
    {
        this.nom = s;
    }
    public int Getpow()
    {
        return pow;
    }
    public int Getpv()
    {
        return pv;
    }
    public int Getrole()
    {
        return role;
    }
    public int Getetat()
    {
        return etat;
    }

    public void Etat(int n)
    {
        this.etat = n;
    }

    public void Affichage()
    {
        Console.WriteLine(this.nom + "\t" + this.pv + " / " + this.pvmax);
    }

    public void Aff2(Combattant p,int tour)
    {
        int flag = 0;
        while (flag == 0)
        {
            Console.SetCursorPosition(0, 7);

            if (tour == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nTOUR DU JOUEUR 1\n");
            }

            else
            {           
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\nTOUR DU JOUEUR 2\n");
            }

            Console.SetCursorPosition(0, 10);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("[A] - ATTAQUE");

            int s = p.Getetat();

            if (s == 2)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
            }

            this.Role();

            Console.ForegroundColor = ConsoleColor.White;

            char c = Console.ReadKey(true).KeyChar;

            if ((c == 'a') || (c == 'A'))
            {
                if (s == 2)
                {
                    p.Etat(0);
                }

                this.Attaque(p);
                flag++;
            }

            else if ((c == 's') || (c == 'S'))
            {
                if (s == 0)
                {
                    this.AttSpe(p);
                    flag++;
                }

                else
                {
                    Console.SetCursorPosition(0, 4);
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("!! Impossible pour le moment - Doit attendre 1 tour !!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
        }

    }

    public virtual void Aff3(Combattant p) 
    {
        Console.Write(" a subit ");
        int P = p.Getpow();
        Console.Write(P);
        Console.WriteLine(" degats");
    }

    public virtual void AffSpe(Combattant p) { }

    public virtual void Role() { }

    public virtual void Type() 
    {

    }

    public void Attaque(Combattant p)
    {
        p.pv = p.pv - this.pow;

        if (p.pv < 0)
        {
            p.pv = 0;
        }

        p.etat = 1;
    }

    public virtual void AttSpe(Combattant p) {}

    public virtual void Degats(Combattant p, int pow)
    {
        p.pv = p.pv - pow;

        if (p.pv < 0)
        {
            p.pv = 0;
        }
    }

    public void Fin()
    {
        Console.WriteLine("COMBAT TERMINER\n\n");

        if (this.Getpv() <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("VICTOIRE DU JOUEUR 2\n\n");
            Console.ForegroundColor = ConsoleColor.White;
        }

        else
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("VICTOIRE DU JOUEUR 1\n\n");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }

    


    

   /* public void Baissepv(Combattant p)
    {
        for(int i=this.pv;i<(this.pv-p.pow)
   {

        Console.WriteLine(this.nom + "\t" + i + " / " + this.pvmax);
   }
    }*/

}






