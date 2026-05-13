using System;
using System.Collections.Generic;
using System.Text;

namespace Combat
{
    public class Mage : Combattant
    {
        //public Mage(int etat) : base(etat)
        public Mage() : base(0)
        {
            this.pvmax = 300;
            this.pv = 300;
            this.pow = 40;
            this.role = Combat.Role.Mage;
            this.element = Element.Plante;
        }

        public override void AttSpe(Combattant p)
        {
            this.pv = this.pv + Constantes.VALEUR_SOINS;

            if (this.pv > this.pvmax)
            {
                this.pv = this.pvmax;
            }

            p.Etat(Combat.Etat.Cooldown);
        }

        public override void Role()
        {
            Console.WriteLine("[S] - SOINS");
        }

        public override void AffSpe(Combattant p)
        {
            Console.Write(" s'est soigné de ");
            int P = Constantes.VALEUR_SOINS;
            Console.Write(P);
            Console.WriteLine(" PV"); 
        }
        public override void DireSpe()
        {
            Console.WriteLine("Soins : soigne " + Constantes.VALEUR_SOINS + " PV");
        }
    }
}
