using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using Combat;

namespace Combat
{
    public class Combattant
    {
        protected string nom;
        protected int pvmax;
        protected int pv;
        protected int pow;
        protected Etat etat;
        protected Role role;
        protected Element element;
        protected int tour;

        public Combattant(Etat etat) 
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
        public Role Getrole()
        {
            return role;
        }
        public Etat Getetat()
        {
            return etat;
        }

        public void Etat(Etat n)
        {
            this.etat = n;
        }

        public void Affichage()
        {
            if (this.Getetat() != Combat.Etat.Attaque)
            {
                if (this.role == Combat.Role.Guerrier)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }

                else if (this.role == Combat.Role.Mage)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                else if (this.role == Combat.Role.Tank)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                }

                Console.Write(this.nom);

                Console.ForegroundColor = ConsoleColor.White;
            }

            else
            {
                Console.Write(this.nom);
            }

            Console.WriteLine("\t" + this.pv + " / " + this.pvmax);
        }

        public void Aff2(Combattant p, int tour)
        {
            bool flag = false;
            while (flag == false)
            {
                Console.SetCursorPosition(0, 7);

                if (tour == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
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

                Etat s = p.Getetat();

                if (s == Combat.Etat.Cooldown)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }

                this.Role();

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("[Q] - INFOS");

                char c = Console.ReadKey(true).KeyChar;

                if ((c == 'a') || (c == 'A'))
                {
                    if (s == Combat.Etat.Cooldown)
                    {
                        p.Etat(Combat.Etat.Defaut);
                    }

                    this.Attaque(p);
                    flag = true;
                }

                else if ((c == 's') || (c == 'S'))
                {
                    if (s == Combat.Etat.Defaut)
                    {
                        this.AttSpe(p);
                        flag = true;
                    }

                    else
                    {
                        Console.SetCursorPosition(0, 4);
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("!! Impossible pour le moment - Doit attendre 1 tour !!");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }

                else if ((c == 'q') || (c == 'Q'))
                {
                    this.Stat(p,tour);

                    if(tour == 0)
                    {
                        this.Affichage();
                        p.Affichage();
                    }

                    else if (tour == 1)
                    {
                        p.Affichage();
                        this.Affichage();
                    }

                }
            }

        }

        public virtual void Aff3(Combattant p)
        {
            if (p.Getetat() == Combat.Etat.Echec)
            {
                Console.SetCursorPosition(0, 6);
                Console.WriteLine("L'attaque echoue");
                p.Etat(Combat.Etat.Defaut);
            }

            else
            {
                Console.Write(" a subit ");
                int P = p.Getpow();
                Console.Write(P);
                Console.WriteLine(" degats");
            }
        }

        public void Stat(Combattant p, int tour) 
        {
            bool flag = false;

            while (flag == false)
            {
                Console.Clear();

                if(tour == 0)
                {
                    this.Affichage();
                    p.Affichage();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("\n\nJoueur 1 : ");
                }

                else if (tour == 1)
                {
                    p.Affichage();
                    this.Affichage();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("\n\nJoueur 2 : ");
                }

                Console.WriteLine(this.nom);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(this.role + " de type : ");

                if (this.element == Element.Feu)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }

                else if (this.element == Element.Plante)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                else if (this.element == Element.Eau)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                }

                Console.WriteLine(this.element);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Puissance : " + this.pow);
                Console.Write("Capacite : ");
                DireSpe();
                Console.WriteLine("\n\n[Z] - POUR FERMER");

                char c = Console.ReadKey(true).KeyChar;

                if ((c == 'z') || (c == 'Z'))
                {
                    Console.Clear();
                    flag = true;
                }
            }
        }

        public virtual void DireSpe()  { }
        public virtual void AffSpe(Combattant p) { }

        public virtual void Role() { }

        public int Potentiel()
        {
            Random rand = new Random();
            int n = rand.Next(0, 100);
            return (n);
        }


        public void Attaque(Combattant p)
        {
            if((this.element == Element.Feu) && (p.element==Element.Plante)||
                (this.element == Element.Plante) && (p.element == Element.Eau)||
                (this.element == Element.Eau) && (p.element == Element.Feu))
            {
                p.pv = p.pv - (int)(this.pow*Constantes.COEFFICIENT_COUP_CRITQUES);
                p.etat = Combat.Etat.Attaque;
            }

            else
            {
                int n = Potentiel();

                if(n<=80)
                {
                    p.pv = p.pv - this.pow;
                    p.etat = Combat.Etat.Attaque;
                }

                else
                {
                    //p.pv = p.pv;
                    this.Etat(Combat.Etat.Echec);
                }

                //p.pv = (int)(p.pv - (this.pow * ((double)n / 10)));
            }
            

            if (p.pv < 0)
            {
                p.pv = 0;
            }

            
        }

        public virtual void AttSpe(Combattant p) { }

        public virtual void Degats(Combattant p, int pow)
        {
            p.pv = p.pv - pow;

            if (p.pv < 0)
            {
                p.pv = 0;
            }
        }

        //public bool CheckTypes(Combattant p)
        //{
        //    if ((this.element == Element.Feu) && (p.element == Element.Plante))
        //    {
        //        return true;
        //    }
            
        //}

        public void Fin()
        {
            Console.WriteLine("COMBAT TERMINER\n\n");

            if (this.Getpv() <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("VICTOIRE DU JOUEUR 2\n\n");
                Console.ForegroundColor = ConsoleColor.White;
            }

            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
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
}






