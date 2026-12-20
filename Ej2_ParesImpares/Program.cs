using System;
using System.Threading;

// Ejercicio 2 - Pares e impares
// Dos hilos usan el mismo método: cada uno recibe el número por el que empieza.
// El hilo de pares empieza en 0 y el de impares en 1; los dos van de 2 en 2.

class Ej2
{
    const int LIMITE = 10;      // para la pregunta 2 se cambia a 1000
    const bool CON_SLEEP = true; // para la pregunta 2 se pone a false

    static void Escribir(object inicio)
    {
        int desde = (int)inicio;
        for (int n = desde; n <= LIMITE; n += 2)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {n}");
            if (CON_SLEEP)
                Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread pares = new Thread(Escribir);
        pares.Name = "pares";

        Thread impares = new Thread(Escribir);
        impares.Name = "impares";

        // Start(objeto) pasa el parámetro al método Escribir
        pares.Start(0);
        impares.Start(1);

        pares.Join();
        impares.Join();

        Console.WriteLine("Fin");
    }
}
