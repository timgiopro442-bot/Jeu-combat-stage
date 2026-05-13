using Combat;
using System;
using System.Collections.Generic;
using System.Text;

namespace Combat
{
    public class Intro
    {
        private string nom;
        private int j;
        private Role role;

        public Intro(int j)
        {
            this.j = j;
        }

        public void Debut()
        {
            bool flag = false;

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("NOM DU ");

            if (this.j == 1)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }

            else if (this.j == 2)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }

            Console.Write("JOUEUR " + this.j);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" : ");
            this.nom = Console.ReadLine();

            Console.SetCursorPosition(30, 7);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Plante");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("------> ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Eau");
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(30, 6);
            Console.Write("    v         \\");
            Console.SetCursorPosition(30, 5);
            Console.Write("     /       \\");
            Console.SetCursorPosition(30, 4);
            Console.Write("      /     ^");
            Console.SetCursorPosition(30, 3);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("        Feu");
            Console.ForegroundColor = ConsoleColor.White;

            Console.SetCursorPosition(0, 2);
            Console.Write("\n\n[1] - ");
            Console.ForegroundColor = ConsoleColor.Red;
             Console.WriteLine("GUERRIER");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("[2] - ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("MAGE");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("[3] - ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("TANK");
            Console.ForegroundColor = ConsoleColor.White;
            while (flag == false)
            {
                Console.SetCursorPosition(0, 9);
                Console.Write("\nCHOISIR ROLE : ");
                char c = Console.ReadKey(true).KeyChar;

                if ((c == '1') || (c == '&'))
                {
                    this.role = Role.Guerrier;
                    Console.Write("\n\nROLE DU ");

                    if (this.j == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }

                    else if (this.j == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }

                    Console.Write("JOUEUR " + this.j);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(" : ");

                    //ConsoleUtilitaire.PrintWithColor("JOUEUR " + this.j + " : ");



                    ConsoleUtilitaire.PrintWithReturnWhite("GUERRIER", ConsoleColor.Red);



                    Thread.Sleep(1200);
                    flag = true;
                }

                else if ((c == '2') || (c == 'é'))
                {
                    this.role = Role.Mage;
                    Console.Write("\n\nROLE DU ");

                    if (this.j == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }

                    else if (this.j == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }

                    Console.Write("JOUEUR " + this.j);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(" : ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("MAGE");
                    Console.ForegroundColor = ConsoleColor.White;
                    Thread.Sleep(1200);
                    flag = true;
                }

                else if ((c == '3') || (c == '"'))
                {
                    this.role = Role.Tank;
                    Console.Write("\n\nROLE DU ");

                    if (this.j == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }

                    else if (this.j == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }

                    Console.Write("JOUEUR " + this.j);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(" : ");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("TANK");
                    Console.ForegroundColor = ConsoleColor.White;
                    Thread.Sleep(1200);
                    flag = true;
                }

                else
                {
                    Console.SetCursorPosition(0, 10);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("MAUVAISE SAISIE");
                    Console.ForegroundColor = ConsoleColor.White;
                    Thread.Sleep(800);
                    Console.SetCursorPosition(0, 5);
                }
            }
        }

        public string Getnom()
        {
            return this.nom;
        }

        public void Attribution(out Combattant p)
        {
            if (this.role == Role.Guerrier)
            {
                p = new Guerrier();
            }

            else if (this.role == Role.Mage)
            {
                p = new Mage();
            }

            else if (this.role == Role.Tank)
            {
                p = new Tank();
            }

            else
            {
                throw new Exception("ROLE INVALIDE");
            }

            p.Setnom(this.nom);
        }


    }
}



