using System;
using System.Threading;

// Ejercicio 1 - Start() y Run()
// Versión final: Ana y Beto trabajan a la vez en dos hilos
// y "Fin de Main" sale siempre el último gracias a Join().

class Saludo
{
    private readonly string nombre;

    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        // Cada Saludo se ejecuta en su propio hilo.
        // Se pasa el método Run (sin paréntesis): lo llamará el hilo al arrancar.
        Thread hiloAna = new Thread(a.Run);
        Thread hiloBeto = new Thread(b.Run);

        hiloAna.Start();
        hiloBeto.Start();

        // Main espera a que acaben los dos hilos antes de seguir
        hiloAna.Join();
        hiloBeto.Join();

        Console.WriteLine("Fin de Main");
    }
}
