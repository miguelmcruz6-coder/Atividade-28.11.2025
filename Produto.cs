using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28._11._2025
{
    public class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public Produto(string nome, double preco, int quantidade)
        {
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
            Console.WriteLine("\nProduto criado com sucesso!");
        }
        public void ExibirProduto()
        {
            Console.WriteLine($"\nInformações do produto:\nNome: {Nome}\nPreço: {Preco}\nQuantidade: {Quantidade}");
        }
        public void CalcularTotal()
        {
            Console.WriteLine($"Preço Total: {Preco * Quantidade}\n");
        }
    }
}