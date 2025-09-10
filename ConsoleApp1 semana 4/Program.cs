using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1_semana_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //   Elabore un programa que calcule el IMC(índice de masa corporal) dados
            //    el peso y la altura y determine si es o no óptimo para su salud; según la
            //     interpretación del IMC es óptimo si se encuentra entre 20 y 25.


            //ENTRADA(lods datos necesarios para la resolucion del problema)
            float peso, altura, IMC;// 80.5   1,81
            Console.WriteLine("Ingrese  su peso : ");
            peso = float.Parse(Console.ReadLine());
            Console.Write("Ingrese  su altura (1.80)cm :");
            altura = float.Parse(Console.ReadLine());

            //PROCESO(Logica resolver el problema)

            //INC =peso /(altura * altura);
            IMC = peso/(float) Math.Pow(altura ,2);



            //SALIDA(imprimir el resultadop)

            if(IMC>30)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("obeso");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (IMC >= 25)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("sobre peso");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (IMC >= 18.5)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("normal");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("bajo+");
                Console.ForegroundColor = ConsoleColor.White;
            }




                Console.WriteLine("TU IMC es: " + IMC);
                Console.ReadKey();
        }
    }
}
