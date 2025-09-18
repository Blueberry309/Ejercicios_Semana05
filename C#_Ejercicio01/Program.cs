using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Ejercicio01
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Ingrese el precio del producto elegido: ");
            int PrecioP = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("Ingrese su codigo de descuento:");
            Console.WriteLine("[1]Estudiante [2]Empleado [3]Cliente frecuente");
                double Codigo=Convert.ToDouble(Console.ReadLine());
            double Descuento = 0;
            if (Codigo == 1)
            {
                Descuento = 0.10;
            }
            else if (Codigo == 2)
            {
                Descuento = 0.15;
            }
            else if (Codigo == 3)
            {
                Descuento = 0.20;
            }
            else
            {
                Console.WriteLine("Este codigo no es valido");
            }

            Double PrecioF = PrecioP-(PrecioP * Descuento);

            if (PrecioP > 500 )
            {
                Console.WriteLine("Como su compra supera los $500, le daremos un 5% adicional");
                PrecioF -= PrecioF * 0.05;
            }
            Console.WriteLine("Precio original del producto: "+PrecioP);
            Console.WriteLine("Descuento aplicado: "+Descuento*100 + "%");
            Console.WriteLine($"El precio final es: {PrecioF:F2}");
        }
    }
}
