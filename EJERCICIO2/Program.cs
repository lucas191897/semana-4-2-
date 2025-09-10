using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Generar un numero aleatorio entre 1 y 5 , y de acuerdo con el numero obtenido indicar que premio obtuvo:
            //▪ < 1 > 0 soles
            //▪ < 2 > 5 soles
            //▪ < 3 > 10 soles
            //▪ < 4 > 20 soles
            //▪ < 5 > 50 soles

            Random r = new Random();//Declarar una variable de tipo random  o aleaatoria
            int NumeroGenerado = r .Next(1,6);

            switch(NumeroGenerado)
            {
                case 1:
                Console.WriteLine(" soles");
                  break;
                case 2:
                 Console.WriteLine("5 soles");
                 break;
                case 3:
                    Console.WriteLine("10 soles");
                    break;
                case 4:
                    Console.WriteLine("20 sole");
                    break;
                case 5:
                    Console.WriteLine("50 soles ");
                    break;
                default://else
                    break;


            }
        }
    }
}
