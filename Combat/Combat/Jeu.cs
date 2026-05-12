using Combat;
using System;
using System.Collections.Generic;
using System.Text;

namespace Combat
{
    public class Jeu
    {
        public static int tour = 0 ;
        public int Tour_PAS_STATIC;

        public Jeu()
        {
            Tour_PAS_STATIC = 0;
        }

        public static void incrementTour()
        {
            tour += 1;
        }

        public void incrementTourPasStatic()
        {
            Tour_PAS_STATIC += 1;
            tour += 1;
        }

        public static int getTourStatic()
        {
            return tour;
        }

        public override string? ToString()
        {
            
            return "tour pas static " + this.Tour_PAS_STATIC + "   Tour static " + tour;
        }
    }
}




//var j = new Jeu();
//var j2 = new Jeu();
//var j3 = new Jeu();

//j.incrementTourPasStatic();
//j2.incrementTourPasStatic();
//j3.incrementTourPasStatic();


//Console. (j);