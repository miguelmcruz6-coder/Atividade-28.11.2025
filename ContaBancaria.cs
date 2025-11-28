using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28._11._2025
{
    public class ContaBancaria
    {
        public string NumeroConta { get; set; }
        public double Saldo { get; set; }
        public double Valor { get; set; }
        public void Depositar()
        {
            Saldo += Valor;
            Console.WriteLine($"Depósito de R$ {Valor} realizado com sucesso.\n");
        }
        public void Sacar()
        {
            if (Saldo >= Valor)
            {
                Saldo -= Valor;
                Console.WriteLine($"Saque de R$ {Valor} realizado com sucesso.\n");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente para o saque.\n");
            }
        }
        public void ExibirSaldo()
        {
            Console.WriteLine($"Saldo atual: R$ {Saldo}\n");
        }
    }
}