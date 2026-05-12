using Combat.Geo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Combat.Geo
{
    public abstract class FormeGeo
    {

        public abstract int calculerAire();

        public virtual string Decrire()
        {
            return "Forme geometrique";
        }

    }
}


//c.calculerAire();

//c = new Carre();
//c.calculerAire();

//FormeGeo c = null;
//while (true)
//{
//    Console.WriteLine("Taper 1 pour l'aire du rectangle et 2 pour celui du carre");
//    var a = Console.ReadKey().KeyChar;
//    if (a.ToString() == "1")
//    {
//        c = new Rectangle();

//    }
//    else if (a.ToString() == "2")
//    {
//        c = new Carre();

//    }
//    else if (a.ToString() == "3")
//    {
//        c = new Triangle();
//    }
//    Console.WriteLine(c.Decrire());
//    Console.WriteLine(c.calculerAire());
//}
