using Recup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recup
{
    internal class Program
    {
        static void Main(string[] args)
        {



            Quadrato[] quadrati = new Quadrato[10];
            string input;



            // Prende in input i lati dei quadrati
            for (int i = 0; i < quadrati.Length; i++)
            {

                quadrati[i] = new Quadrato();
                Console.WriteLine($"Inserire {i + 1} lato: ");


                do
                {
                    input = Console.ReadLine();
                    if (!float.TryParse(input, out quadrati[i]._lato))
                        Console.WriteLine("Inserire il numero corretto!");
                    else if (float.Parse(input) < 0)
                        Console.WriteLine("Il numero deve essere positivo!");

                } while (!float.TryParse(input, out quadrati[i]._lato) || quadrati[i]._lato < 0);


            }

            // Stampa aree dei quadrati
            for (int i = 0; i < quadrati.Length; i++)
            {
                Console.WriteLine($"Area del {i + 1} quadrato = {quadrati[i].calcolaArea(quadrati[i]._lato)}");
            }

            Console.WriteLine();
            Quadrato quadratoPiuGrande = TrovaQuadratoPiuGrande(quadrati);
            

            Console.WriteLine($"Il quadrato piu grande e` il {TrovaIndiceQuadratoPiuGrande(quadrati) + 1} quadrato");
            Console.WriteLine($"Area del quadrato piu grande: {quadratoPiuGrande.calcolaArea(quadratoPiuGrande._lato)}");
            Console.WriteLine($"Lato del quadrato piu grande: {quadratoPiuGrande._lato}");


        

        }

        static Quadrato TrovaQuadratoPiuGrande(Quadrato[] quadrati)
        {
            if (quadrati == null || quadrati.Length == 0)
                return null;

            Quadrato max = quadrati[0];

            for(int i = 0; i < quadrati.Length; i++)
            {
                if (quadrati[i] != null && quadrati[i].calcolaArea(quadrati[i]._lato) > max.calcolaArea(quadrati[0]._lato))
                {
                    max = quadrati[i];
                }
            }

            return max;
        }

        static int TrovaIndiceQuadratoPiuGrande(Quadrato[] quadrati)
        {
            if (quadrati == null || quadrati.Length == 0)
                return -1; 

            int maxIndex = 0;
            Quadrato max = quadrati[0];

            for (int i = 1; i < quadrati.Length; i++)
            {
                if (quadrati[i] != null && quadrati[i].calcolaArea(quadrati[i]._lato) > max.calcolaArea(quadrati[0]._lato))
                {
                    maxIndex = i;
                }
            }

            return maxIndex;
        }


    }


    class Quadrato
    {
        public float _lato; 
        public float calcolaArea(float lato)
        {
            return lato * lato;
        }
    }



}


