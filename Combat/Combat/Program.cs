using Combat;

using System;
using System.Runtime.InteropServices;
using System.Threading;
class Program
{

    static void Main(string[] args)
    {
        Intro n1 = new Intro(1);
        Intro n2 = new Intro(2);
        

        n1.Debut();
        n2.Debut();

        Console.Clear();
        Combattant p1;
        Combattant p2;

        n1.Attribution(out p1);
        n2.Attribution(out p2);

        int tour = 0;
       
        while ((p1.Getpv() > 0) && (p2.Getpv() > 0))
        {
            Display(p1, p2,tour);


            if (tour == 0)
            { 
                p1.Aff2(p2,tour);
                tour++;
            }

            else
            {
                 p2.Aff2(p1,tour);
                 tour--;
            }

            Console.Clear();
        }

        Display(p1, p2,tour);
        Console.Clear();

        p1.Fin();
    }


    static void Display(Combattant p1, Combattant p2, int tour)
    {
        int vit = 800;

     //  ConsoleColor r = ConsoleColor.Red;

        if (p1.Getetat() !=Combat.Etat.Defaut||p2.Getetat()!= Combat.Etat.Defaut)
        {
            if (p1.Getetat() == Etat.Attaque|| p1.Getetat() == Etat.Cooldown)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                p1.Affichage();
                Console.ForegroundColor = ConsoleColor.White;
                p2.Affichage();

                if (p1.Getetat() != Etat.Cooldown)
                {
                    p1.Etat(Etat.Defaut);
                }
            }
    
            else if (p2.Getetat() == Etat.Attaque|| p2.Getetat() == Etat.Cooldown)
            {
                p1.Affichage();
                Console.ForegroundColor = ConsoleColor.Red;
                p2.Affichage();
                Console.ForegroundColor = ConsoleColor.White;

                if(p2.Getetat()!=Etat.Cooldown)
                {
                    p2.Etat(Etat.Defaut);
                }
                    
            }



            //else if (p1.Getetat() == 2)
            //{
            //    if (p1.Getrole() == 0)
            //    {
                    
            //        p1.Affichage();
            //        Console.ForegroundColor = ConsoleColor.Green;
            //        p2.Affichage();
            //        Console.ForegroundColor = ConsoleColor.White;
            //    }

            //    else if (p1.Getrole() == 1)
            //    {
            //        Console.ForegroundColor = ConsoleColor.Green;
            //        p1.Affichage();
            //        Console.ForegroundColor = ConsoleColor.White;
            //        p2.Affichage(); 
            //    }
            //}

            //else if (p2.Getetat() == 2)
            //{

            //    if (p2.Getrole() == 0)
            //        {
            //            Console.ForegroundColor = ConsoleColor.Blue;
            //            p1.Affichage();
            //            Console.ForegroundColor = ConsoleColor.White;
            //            p2.Affichage();   
            //        }

            //        else if (p2.Getrole() == 1)
            //        {
                        
            //            p1.Affichage();
            //            Console.ForegroundColor = ConsoleColor.Blue;
            //            p2.Affichage();
            //            Console.ForegroundColor = ConsoleColor.White;
            //        }
            //}


            Console.SetCursorPosition(0, 5);
            Console.Write("\nLe ");

            if(tour==0)
            {
                Tour(tour);

                if(p1.Getetat()==Etat.Cooldown)
                {
                    p2.AffSpe(p1);
                }

                else
                {
                    p1.Aff3(p2);
                }
                
            }

            else
            {
                Tour(tour);

                if (p2.Getetat() == Etat.Cooldown)
                {
                    p1.AffSpe(p2);
                }

                else
                {
                    p2.Aff3(p1);
                }
            }

            Thread.Sleep(vit);
            Console.SetCursorPosition(0, 0);
            p1.Affichage();
            p2.Affichage();
        }

        else
        {
            p1.Affichage();
            p2.Affichage();
        }
    }

    static void Tour(int t)
    {
        if (t == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Joueur 1");
            Console.ForegroundColor = ConsoleColor.White;
        }

        else
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Joueur 2");
            Console.ForegroundColor = ConsoleColor.White;
        }

    }
}

