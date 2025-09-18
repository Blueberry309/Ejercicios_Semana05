using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Ejercicio_02
{
    internal class Program
    {
        static void Main()
        {
            string Calificacion;
            Console.Write("Escribe tu nota: ");
            int nota = Convert.ToInt16 (Console.ReadLine());

            if (nota < 0 || nota > 20)
            {
                Console.WriteLine("La nota debe estar entre 0 a 20");
                
            }

            if (nota >= 0 && nota <= 10)
                Calificacion = "Desaprobado";
            else if (nota >= 11 && nota <= 13)
                Calificacion = "Regular";
            else if (nota >= 14 && nota <= 17)
                Calificacion = "Bueno";
            else if (nota >= 18 && nota <= 20)
                Calificacion = "Excelente";
            else
                Calificacion = "Nota fuera de rango";

            Console.WriteLine("Tu nota es: " + nota + Calificacion);
            if (nota >= 14 && nota % 2 == 0)
            {
                Console.WriteLine("Buen desempeño con nota par");
            }
            if (nota % 2 != 0 || nota < 11)
            {
                Console.WriteLine("Necesita reforzar");
            }
            double raiz = Math.Sqrt(nota);
            double cubo = Math.Pow(nota, 3);

            Console.WriteLine($"Raíz cuadrada de la nota: {raiz:F1}");
            Console.WriteLine($"Potencia al cubo de la nota: {cubo}");
        }
    }
}
