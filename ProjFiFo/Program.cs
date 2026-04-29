using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {   //se usa queue quando precisa-se garantir a ordem 
        Queue<string> fila = new Queue<string>();
        //enqueue adiciona um elemento no final da fila
        fila.Enqueue("João");  //primeiro a entrar   //primeio a sair
        fila.Enqueue("Maria"); //segundo a entrar   //segundo a sair
        fila.Enqueue("Carlos"); //terceiro a entrar   //terceiro a sair
        //igual uma fila normal, o primeiro a entrar é o primeiro a sair (FIFO)
        Console.WriteLine("Fila atual:");
        ExibirFila(fila);
        Console.WriteLine();

        while (fila.Count > 0)
        {   //dequeue remove o elemento do início da fila e retorna ele
            string atendido = fila.Dequeue();
            Console.WriteLine($"Atendendo: {atendido}");

            Console.WriteLine("Fila restante:");
            ExibirFila(fila);
            Console.WriteLine();
        }
        Console.WriteLine("Fila vazia!");
    }
    static void ExibirFila(Queue<string> fila)
    {
        foreach (var pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }
    }
}