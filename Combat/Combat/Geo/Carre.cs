using System;
using System.Collections.Generic;
using System.Text;

namespace Combat.Geo
{
    public class Carre : FormeGeo
    {
        public int cote;

        public Carre()
        {
            cote = 10;
        }

        public Carre(int cote)
        {
            this.cote = cote;
        }

        public override int calculerAire()
        {
            return cote * cote;
        }
        public override string Decrire()
        {
            return "Carre";
        }
    }
}
