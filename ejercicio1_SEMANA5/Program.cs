using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio1_SEMANA5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer1();
            Console.ReadKey();
        }

        static void ejer1()
        {
            Console.Write("Ingrese el precio del producto: S/ ");
            double precio = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el número en el que pertenece (1. Estudiante / 2. Empleado / 3. Cliente Frecuente): ");
            int codigo = int.Parse(Console.ReadLine());

            double descuento = 0;

            if (codigo == 1) //estudiante
            {
                descuento = 0.10;
            }

            else if (codigo == 2) //empleado
            {
                descuento = 0.15;
            }

            else if (codigo == 3) //cliente
            {
                descuento = 0.20;
            }

            else
            {
                Console.WriteLine("Código no válido!!!");
            }

            double preciofinal = precio - (precio * descuento);

            if (precio > 500)
            {
                preciofinal = preciofinal - (preciofinal * 0.05);
            }
            Console.WriteLine("El precio final es: " + preciofinal.ToString("F2"));
        }

        static void ejer2()
        {
            Console.Write("Ingrese una nota (0-20): ");
            int nota = int.Parse(Console.ReadLine());

            
            if (nota < 0 || nota > 20)
            {
                Console.WriteLine("Error: La nota debe estar entre 0 y 20.");
                return; 
            }

            
            string clasificacion = "";
            switch (nota)
            {
                case int n when (n >= 0 && n <= 10):
                    clasificacion = "Desaprobado";
                    break;
                case int n when (n >= 11 && n <= 13):
                    clasificacion = "Regular";
                    break;
                case int n when (n >= 14 && n <= 17):
                    clasificacion = "Bueno";
                    break;
                case int n when (n >= 18 && n <= 20):
                    clasificacion = "Excelente";
                    break;
            }

            Console.WriteLine("Clasificación: " + clasificacion);

            
            if (nota >= 14 && nota % 2 == 0)
            {
                Console.WriteLine("Buen desempeño con nota par.");
            }
            else if (nota % 2 != 0 || nota <= 11)
            {
                Console.WriteLine("Necesita reforzar.");
            }

            
            double raiz = Math.Sqrt(nota);
            double cubo = Math.Pow(nota, 3);

            Console.WriteLine("Raíz cuadrada: " + raiz.ToString("F1"));
            Console.WriteLine("Cubo de la nota: " + cubo);

        }

    }
}
