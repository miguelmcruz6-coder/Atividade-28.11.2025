// // 10 Exercícios de Orientação ao Objeto em C#

// using EAD_28._11._2025;

// // 1. Crie uma classe chamada Pessoa contendo os atributos:

// // Nome (string)
// // Idade (int)

// // - Implemente um método chamado ExibirDados(), que deve exibir no console:

// // Nome: <nome>
// // Idade: <idade>

// // Na program, instancie um objeto da classe Pessoa, atribua valores aos atributos e chame o método ExibirDados().


// Pessoa pessoa = new Pessoa();


// Console.WriteLine("\nDigite o nome da pessoa:");
// pessoa.Nome = Console.ReadLine()!;

// Console.WriteLine("\nDigite a idade da pessoa:");
// pessoa.Idade = int.Parse(Console.ReadLine()!);

// pessoa.ExibirDados();



// // 2 – Classe com Operações

// // Crie uma classe chamada ContaBancaria com os seguintes atributos:

// // NumeroConta (string)

// // Saldo (double)

// // Implemente os métodos:

// // Depositar(double valor)

// // Sacar(double valor) (permitir o saque somente se houver saldo disponível)

// // ExibirSaldo()

// // Na program, simule operações de depósito, saque e exibição do saldo.


// ContaBancaria conta = new ContaBancaria();


// Console.WriteLine("\nDigite o número da conta bancária:");
// conta.NumeroConta = Console.ReadLine()!;

// Console.WriteLine("\nDigite o saldo:");
// conta.Saldo = double.Parse(Console.ReadLine()!);

// Console.WriteLine("\nDigite o valor para depósito:"); 
// conta.Valor = double.Parse(Console.ReadLine()!);
// conta.Depositar();

// Console.WriteLine("\nDigite o valor para sacar:"); 
// conta.Valor = double.Parse(Console.ReadLine()!);
// conta.Sacar();

// conta.ExibirSaldo();



// // 3 – Classe com Métodos que Retornam Valores

// // Crie uma classe chamada Calculadora com os métodos:

// // Somar(int a, int b)

// // Subtrair(int a, int b)

// // Multiplicar(int a, int b)

// // Dividir(int a, int b) (evitando divisão por zero)

// // Na program, teste cada método e apresente os resultados no console.


// Calculadora calculadora = new Calculadora();


// Console.WriteLine("\nDigite o primeiro número:");
// double n1 = double.Parse(Console.ReadLine()!);

// Console.WriteLine("\nDigite o segundo número:");
// double n2 = double.Parse(Console.ReadLine()!);

// calculadora.Somar(n1, n2);
// calculadora.Subtrair(n1, n2);
// calculadora.Multiplicar(n1, n2);
// calculadora.Dividir(n1, n2);



// // 4 – Classe com Construtor

// // Crie uma classe chamada Produto contendo:

// // Nome (string)

// // Preco (double)

// // Quantidade (int)

// // Implemente um construtor que receba os três atributos como parâmetros.

// // Implemente também o método:

// // CalcularTotal(), que deve retornar o valor total do produto (Preço × Quantidade).

// // Na program, crie um objeto utilizando o construtor e apresente o valor total.


// Console.WriteLine("\nDigite o nome do produto:");
// string nome = Console.ReadLine()!;

// Console.WriteLine("\nDigite o preço do produto:");
// double preco = double.Parse(Console.ReadLine()!);

// Console.WriteLine("\nDigite a quantidade do produto:");
// int quantidade = int.Parse(Console.ReadLine()!);

// Produto produto1 = new Produto(nome, preco, quantidade);
// produto1.ExibirProduto();
// produto1.CalcularTotal();



// // 5 – Projeto Aplicado

// // Crie uma classe chamada Aluno contendo:

// // Nome

// // Nota1

// // Nota2

// // Implemente os métodos:

// // CalcularMedia()

// // VerificarSituacao() (retorna “Aprovado”, “Recuperação” ou “Reprovado”, conforme a média)

// // Na program, crie um objeto Aluno, atribua as notas e apresente a média e a situação do aluno.


// Aluno aluno = new Aluno();


// Console.WriteLine("\nDigite o nome do aluno:");
// aluno.Nome = Console.ReadLine()!;

// Console.WriteLine("\nDigite a primeira nota do aluno:");
// aluno.Nota1 = double.Parse(Console.ReadLine()!);

// Console.WriteLine("\nDigite a segunda nota do aluno:");
// aluno.Nota2 = double.Parse(Console.ReadLine()!);

// aluno.ExibirSituacao();


