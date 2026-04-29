using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<string> pilha = new Stack<string>();
        int opcao;

        do
        {
            Console.WriteLine("\n=== MENU (LiFo) ===");
            Console.WriteLine("1 - Inserir");
            Console.WriteLine("2 - Remover");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite o nome: ");
                    string nome = Console.ReadLine();
                    pilha.Push(nome); // Adiciona o nome à pilha
                    Console.WriteLine("Elemento inserido!");
                    Console.WriteLine("\nPilha atual:");
                    if (pilha.Count == 0)
                    {
                        Console.WriteLine("Pilha vazia!");
                    }
                    else
                    {
                        foreach (var item in pilha)
                        {
                            Console.WriteLine(item);
                        }
                    }
                    break;

                case 2:
                    if (pilha.Count > 0)
                    {
                        string removido = pilha.Pop();  // Remove o elemento do topo da pilha
                        Console.WriteLine($"Removido: {removido}");
                        Console.WriteLine("\nPilha atual:");
                        foreach (var item in pilha)
                        {
                            Console.WriteLine(item);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Pilha vazia!");
                    }
                    
                    break;

                case 0:
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }
}