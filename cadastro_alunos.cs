using System;
using System.Collections.Generic;

class Aluno
{
    public string Nome { get; set; }
    public string Curso { get; set; }
    public double Nota1 { get; set; }
    public double Nota2 { get; set; }
    public double Nota3 { get; set; }

    public Aluno(string nome, double nota1, double nota2, double nota3)
    {
        Nome = nome;
        Curso = "Primeiros passos em C#";
        Nota1 = nota1;
        Nota2 = nota2;
        Nota3 = nota3;
    }

    public double Media()
    {
        return (Nota1 + Nota2 + Nota3) / 3;
    }

    public string Situacao()
    {
        if (Media() >= 7)
        {
            return "Aprovado";
        }
        else if (Media() >= 5)
        {
            return "Recuperação";
        }
        else
        {
            return "Reprovado";
        }
    }
}

class Program
{
    static List<Aluno> alunos = new List<Aluno>();

    static void Main(string[] args)
    {
        int opcao = -1;

        do
        {
            Console.WriteLine("\n===== CADASTRO DE ALUNOS =====");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Buscar aluno");
            Console.WriteLine("4 - Melhor aluno da turma");
            Console.WriteLine("5 - Média geral da turma");
            Console.WriteLine("6 - Remover aluno");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Digite uma opção válida!");
                opcao = -1;
                continue;
            }

            switch (opcao)
            {
                case 1:
                    CadastrarAluno();
                    break;

                case 2:
                    ListarAlunos();
                    break;

                case 3:
                    BuscarAluno();
                    break;

                case 4:
                    MelhorAluno();
                    break;

                case 5:
                    MediaGeral();
                    break;

                case 6:
                    RemoverAluno();
                    break;

                case 0:
                    Console.WriteLine("Sistema encerrado!");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }

    static void CadastrarAluno()
    {
        Console.Write("\nDigite o nome do aluno: ");
        string nome = Console.ReadLine() ?? "";

        double nota1 = LerNota("Digite a primeira nota: ");
        double nota2 = LerNota("Digite a segunda nota: ");
        double nota3 = LerNota("Digite a terceira nota: ");

        Aluno novoAluno = new Aluno(nome, nota1, nota2, nota3);

        alunos.Add(novoAluno);

        Console.WriteLine("\nAluno cadastrado com sucesso!");
    }

    static double LerNota(string mensagem)
    {
        double nota;

        while (true)
        {
            Console.Write(mensagem);

            if (double.TryParse(Console.ReadLine(), out nota))
            {
                if (nota >= 0 && nota <= 10)
                {
                    return nota;
                }
            }

            Console.WriteLine("Nota inválida! Digite um número entre 0 e 10.");
        }
    }

    static void ListarAlunos()
    {
        if (alunos.Count == 0)
        {
            Console.WriteLine("\nNenhum aluno cadastrado.");
            return;
        }

        Console.WriteLine("\n===== LISTA DE ALUNOS =====");

        foreach (Aluno aluno in alunos)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("Nome: " + aluno.Nome);
            Console.WriteLine("Curso: " + aluno.Curso);
            Console.WriteLine("Nota 1: " + aluno.Nota1);
            Console.WriteLine("Nota 2: " + aluno.Nota2);
            Console.WriteLine("Nota 3: " + aluno.Nota3);
            Console.WriteLine("Média: " + aluno.Media().ToString("F2"));
            Console.WriteLine("Situação: " + aluno.Situacao());
        }
    }

    static void BuscarAluno()
    {
        Console.Write("\nDigite o nome do aluno que deseja buscar: ");
        string nomeBusca = Console.ReadLine() ?? "";

        foreach (Aluno aluno in alunos)
        {
            if (aluno.Nome.Equals(nomeBusca, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nAluno encontrado!");
                Console.WriteLine("Nome: " + aluno.Nome);
                Console.WriteLine("Curso: " + aluno.Curso);
                Console.WriteLine("Média: " + aluno.Media().ToString("F2"));
                Console.WriteLine("Situação: " + aluno.Situacao());
                return;
            }
        }

        Console.WriteLine("Aluno não encontrado.");
    }

    static void MelhorAluno()
    {
        if (alunos.Count == 0)
        {
            Console.WriteLine("\nNenhum aluno cadastrado.");
            return;
        }

        Aluno melhor = alunos[0];

        foreach (Aluno aluno in alunos)
        {
            if (aluno.Media() > melhor.Media())
            {
                melhor = aluno;
            }
        }

        Console.WriteLine("\n===== MELHOR ALUNO =====");
        Console.WriteLine("Nome: " + melhor.Nome);
        Console.WriteLine("Média: " + melhor.Media().ToString("F2"));
    }

    static void MediaGeral()
    {
        if (alunos.Count == 0)
        {
            Console.WriteLine("\nNenhum aluno cadastrado.");
            return;
        }

        double soma = 0;

        foreach (Aluno aluno in alunos)
        {
            soma += aluno.Media();
        }

        double media = soma / alunos.Count;

        Console.WriteLine("\nMédia geral da turma: " + media.ToString("F2"));
    }

    static void RemoverAluno()
    {
        Console.Write("\nDigite o nome do aluno que deseja remover: ");
        string nomeBusca = Console.ReadLine() ?? "";

        for (int i = 0; i < alunos.Count; i++)
        {
            if (alunos[i].Nome.Equals(nomeBusca, StringComparison.OrdinalIgnoreCase))
            {
                alunos.RemoveAt(i);
                Console.WriteLine("Aluno removido com sucesso!");
                return;
            }
        }

        Console.WriteLine("Aluno não encontrado.");
    }
}