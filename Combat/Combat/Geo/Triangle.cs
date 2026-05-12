using System;
using System.Collections.Generic;
using System.Text;

namespace Combat.Geo
{
    public class Triangle : FormeGeo
    {
        public int baseVar;
        public int hauteur;
        public Triangle() {
            this.baseVar = 5;
            this.hauteur = 2;
        }

        public override int calculerAire()
        {
            return baseVar * hauteur + 150;
        }

        public override string Decrire()
        {
            return base.Decrire() + " " + "Triangle";
        }
    }
}
