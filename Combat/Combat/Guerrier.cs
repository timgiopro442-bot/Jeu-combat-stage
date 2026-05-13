using Combat;
using System;
using System.Collections.Generic;
using System.Text;

namespace Combat
{
    public class Guerrier : Combattant
    {
        public Guerrier() : base(0)
        {
            this.pvmax = 200;
            this.pv = 200;
            this.pow = 50;
            this.role = Combat.Role.Guerrier;
            this.element = Element.Feu;
        }

        /*public Guerrier(int etat) : base(etat)
        {
            this.pvmax = 200;
            this.pv = 200;
            this.pow = 50;
            this.role = 0;
        }*/

        /*public override void Type()
        {
            Type.Feu
        }*/
        public override void AttSpe(Combattant p)
        {
            Degats(p, (pow * Constantes.COEFICIENT_ATTSPE_GUERRIER));
            p.Etat(Combat.Etat.Cooldown);

        }
        public override void Role()
        {
            Console.WriteLine("[S] - ATTAQUE SPECIALE");
        }

        public override void AffSpe(Combattant p)
        {
            Console.Write(" a subit ");
            Console.Write(this.pow * Constantes.COEFICIENT_ATTSPE_GUERRIER);
            Console.WriteLine(" degats");
        }

        public override void DireSpe()
        {
            Console.WriteLine("Attaque Spéciale : x2 Degats");
        }


        /*public override string? ToString()
        {
            return base.ToString() + " " + this.nom;
        }*/
    }
}
