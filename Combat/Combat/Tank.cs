using System;
using System.Collections.Generic;
using System.Text;

namespace Combat
{
    public class Tank : Combattant
    {
        public Tank() : base(0)
        {
            this.pvmax = 500;
            this.pv = 500;
            this.pow = 40;
            this.role = Combat.Role.Tank;
            this.element = Element.Eau;
        }

        /*public override void AttSpe(Combattant p)
        {
            p.Etat(Combat.Etat.Cooldown);
        }

        public override void Role()
        {
            Console.WriteLine("[S] -  ---");
        }*/

        public override void AffSpe(Combattant p)
        {
            Console.WriteLine(" ne subit aucun degat...");
        }

        public override void DireSpe()
        {
            Console.WriteLine("Aucune...");
        }

    }
}