using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28._11._2025
{
    public class Aluno
    {
        public string Nome { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double CalcularMedia()
        {
            return (Nota1 + Nota2) / 2;
        }
        public string VerificarSituacao()
        {
            double media = CalcularMedia();
            if (media >= 7)
            {
                return "Aprovado";
            }
            else if (media >= 5)
            {
                return "Recuperação";
            }
            else
            {
                return "Reprovado";
            }
        }
        public void ExibirSituacao()
        {
            Console.WriteLine($"Nome do aluno: {Nome}");
            Console.WriteLine($"Média do aluno: {CalcularMedia()}");
            Console.WriteLine($"Situação do aluno: {VerificarSituacao()}\n");
        }
    }
}