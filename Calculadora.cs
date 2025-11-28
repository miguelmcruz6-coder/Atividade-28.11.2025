using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28._11._2025
{
    public class Calculadora
    {
        public void Somar(double a, double b)
        {
            Console.WriteLine($"\nSoma: {a + b}\n");
        }
        public void Subtrair(double a, double b)
        {
            Console.WriteLine($"Subtração: {a - b}\n");
        }
        public void Multiplicar(double a, double b)
        {
            Console.WriteLine($"Multiplicação: {a * b}\n");
        }
        public void Dividir(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine($"Divisão por zero não é permitida.\n");
            }
            else
            {
                Console.WriteLine($"Divisão: {a / b}\n");
            }
        }
    }
}