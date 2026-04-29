using System;
using System.Collections.Generic;

class Processo
{
    public string Nome { get; set; }
    public int TempoRestante { get; set; }

    public Processo(string nome, int tempo)
    {
        Nome = nome;
        TempoRestante = tempo;
    }
}

class Program
{
    static void Main()
    {
        Queue<Processo> fila = new Queue<Processo>();
        int quantum;

        Console.Write("Digite o quantum (tempo por rodada): ");
        quantum = int.Parse(Console.ReadLine());

        Console.Write("Quantos processos deseja adicionar? ");
        int qtd = int.Parse(Console.ReadLine());

        
        for (int i = 0; i < qtd; i++)
        {
            Console.Write($"Nome do processo {i + 1}: ");
            string nome = Console.ReadLine();

            Console.Write($"Tempo de execução do {nome}: ");
            int tempo = int.Parse(Console.ReadLine());

            fila.Enqueue(new Processo(nome, tempo));
        }

        Console.WriteLine("\nINICIANDO ROUND ROBIN\n");

        while (fila.Count > 0)
        {
            Processo atual = fila.Dequeue();

            if (atual.TempoRestante > quantum)
            {
                Console.WriteLine();
                Console.WriteLine($"{atual.Nome} executou por {quantum}");
                atual.TempoRestante -= quantum;

                Console.WriteLine($"{atual.Nome} ainda precisa de {atual.TempoRestante}");
                Console.WriteLine();

                fila.Enqueue(atual); // volta pro final da fila
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine($"{atual.Nome} finalizado!");
            }
        }

        Console.WriteLine("\nTodos os processos foram concluídos!");
    }
}