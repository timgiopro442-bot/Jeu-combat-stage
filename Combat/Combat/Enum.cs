using System;
using System.Collections.Generic;
using System.Text;

namespace Combat
{
    public enum Role
    {
        Guerrier,
        Mage,
        Tank,
    }

    public enum Element
    {
        Feu,
        Eau,
        Plante,
    }

    public enum Etat
    {
        Defaut = 0,
        Attaque = 1,
        Cooldown = 2,
        Echec = 3,
    }
}
