using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28._11._2025
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public void ExibirDados()
        {
            Console.WriteLine($"\nNome: {Nome}");
            Console.WriteLine($"Idade: {Idade} anos\n");
        }
    }
}