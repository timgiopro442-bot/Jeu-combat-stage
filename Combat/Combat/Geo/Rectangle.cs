using System;
using System.Collections.Generic;
using System.Text;

namespace Combat.Geo
{
    public class Rectangle : FormeGeo
    {
        public int longueur;
        public int largeur;

        public Rectangle()
        {
            this.longueur = 10;
            this.largeur = 5;
        }

        public Rectangle(int largeur)
        {
            this.largeur = largeur;
        }

        public Rectangle(int longueur, int largeur)
        {
            this.longueur = longueur;
            this.largeur = largeur;
        }

        public override int calculerAire()
        {
            return longueur * largeur;
        }

        //public int calculerAire()
        //{
        //    return this.largeur * this.longueur;
        //}

        //public int calculerAire(int longueur)
        //{
        //    this.longueur = longueur;
        //    return calculerAire();
        //}

    }
}
