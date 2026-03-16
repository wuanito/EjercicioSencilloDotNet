using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/*Construir un programa que pida por pantalla 3 números y luego diga cuál es el mayor de los números ingresados.

Al ejecutar el programa debe mostrar por ejemplo lo siguiente:

Ingrese primer número: 25

Ingrese segundo número: 18

Ingrese tercer número: 14

El número mayor es: 25

*/


namespace EjercicioSencilloDotNet
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Ingresa el primer numero ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Ingresa el segundo numero ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Ingresa el tercer numero ");
            int num3 = Convert.ToInt32(Console.ReadLine());

            int numMayor;

            if (num1 > num2)
            {
                numMayor = num1;

            }
            else
            {
                numMayor = num2;
            }
            if (numMayor < num3)
            {
                numMayor = num3;
            }


            Console.WriteLine("El numero mayor es {0}", numMayor);
        }
    }
}
