using Combat;
using System;
using System.Collections.Generic;
using System.Text;

public class Intro
{
    private string nom;
    private int j;
    private int role;

    public Intro(int j)
    {
        this.j = j;
    }

    public void Debut()
    {
        bool flag = false;

        Console.Clear();
        Console.Write("NOM DU JOUEUR " + this.j + " : ");
        this.nom = Console.ReadLine();   
        Console.WriteLine("\n\n[1] - GUERRIER");
        Console.WriteLine("[2] - MAGE");
        Console.WriteLine("[3] - TANK");
        while(flag==false)
        {
            Console.Write("\nCHOISIR ROLE : ");
            char c = Console.ReadKey(true).KeyChar;

            if (c == '1')
            {
                this.role = 0;
                Console.Write("\n\nROLE DU ");

                if(this.j==1)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                else if (this.j == 2)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                }

                ConsoleUtilitaire.PrintWithColor("JOUEUR " + this.j + " : ");

                
      
                ConsoleUtilitaire.PrintWithReturnWhite("GUERRIER", ConsoleColor.Blue);
              

           
                Thread.Sleep(1200);
                flag = true;
            }
                
            else if (c == '2')
            {
                this.role = 1;
                Console.Write("\n\nROLE DU ");

                if (this.j == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                else if (this.j == 2)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                }

                Console.Write("JOUEUR " + this.j + " : ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("MAGE");
                Console.ForegroundColor = ConsoleColor.White;
                Thread.Sleep(1200);
                flag = true;
            }

            else if (c == '3')
            {
                this.role = 2;
                Console.Write("\n\nROLE DU ");

                if (this.j == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                else if (this.j == 2)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                }

                Console.Write("JOUEUR " + this.j + " : ");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write("TANK");
                Console.ForegroundColor = ConsoleColor.White;
                Thread.Sleep(1200);
                flag = true;
            }

            else
            {
                Console.SetCursorPosition(0, 6);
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



        if (this.role == 0)
        {
            p = new Guerrier();
        }

        else if (this.role == 1)
        {
            p = new Mage(0);
        }

        else if (this.role == 2)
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



