using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalarioEmpleado
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const double salarioBasico = 450.0;
            const double porcentajeBonoPorHijo = 0.02;

            // Solicitar al usuario el nombre del empleado
            Console.Write("Ingrese el nombre del empleado: ");
            string nombre = Console.ReadLine();

            // Solicitar al usuario el mes
            Console.Write("Ingrese el mes: ");
            string mes = Console.ReadLine();

            // Solicitar al usuario el número de hijos
            Console.Write("Ingrese el número de hijos: ");
            int numeroHijos = int.Parse(Console.ReadLine());

            // Solicitar al usuario el valor anticipado
            Console.Write("Ingrese el valor anticipado (si no hubo anticipos, ingrese 0): ");
            double valorAnticipado = double.Parse(Console.ReadLine());

            // Calcular el bono por hijos
            double bonoPorHijo = numeroHijos * salarioBasico * porcentajeBonoPorHijo;

            // Calcular el salario total
            double salarioTotal = salarioBasico + bonoPorHijo - valorAnticipado;

            // Mostrar el resumen de la información
            Console.WriteLine("\nResumen de la información:");
            Console.WriteLine("Nombre del empleado: " + nombre);
            Console.WriteLine("Mes: " + mes);
            Console.WriteLine("Número de hijos: " + numeroHijos);
            Console.WriteLine("Salario básico: $" + salarioBasico);
            Console.WriteLine("Bono por hijos: $" + bonoPorHijo);
            Console.WriteLine("Valor anticipado: $" + valorAnticipado);
            Console.WriteLine("Salario total a pagar: $" + salarioTotal.ToString("0.00"));

        }
    }
}

