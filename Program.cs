using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana02_Dia06_Colecciones
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("=== ALMACÉN DE MATERIALES ===");
            Console.WriteLine();

            //Crear listas vacías
            List<string> materiales = new List<string>();
            List<double> precios = new List<double>();

            //Añadir elementos
            materiales.Add("Cemento");
            materiales.Add("Mármol");
            materiales.Add("Madera");
            materiales.Add("Acero");
            materiales.Add("Hormigón");

            precios.Add(5.5);
            precios.Add(22.0);
            precios.Add(8.3);
            precios.Add(15.0);
            precios.Add(12.0);

            materiales.Remove("Cemento");
            precios.RemoveAt(0); // Eliminar el precio correspondiente al cemento

            //Recorrer con for usando índice
            Console.WriteLine("--- Lista completa ---");
            for (int i = 0; i < materiales.Count; i++)
            {
                Console.WriteLine(materiales[i] + " → " + precios[i] + " EUR/m");
            }

            //Recorrer con foreach -- más limpio cuando no necesitas el índice
            Console.WriteLine();
            Console.WriteLine("--- Solo nombres ---");
            foreach (string material in materiales)
            {
                Console.WriteLine(material);


            }

            //Propiedades útiles
            Console.WriteLine();
            Console.WriteLine("Total materiales: " + materiales.Count);
            Console.WriteLine("¿Existe el Mármol? " + materiales.Contains("Mármol"));
            Console.WriteLine("El segundo material cuesta " + precios[1] + " EUR/m2");

            Console.ReadLine();
        }
    }
}
