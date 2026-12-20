using System;
using System.Threading;

// Ejercicio 7 - Productor y consumidor con una cola circular monitorizada

class Cola
{
    private readonly int[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public Cola(int tam)
    {
        datos = new int[tam];
    }

    public void Almacenar(int x)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)   // cola llena: el productor espera
                Monitor.Wait(cerrojo);
            datos[sigEnt] = x;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;
            Monitor.PulseAll(cerrojo);          // (1) avisa a los consumidores de que hay un dato nuevo
        }
    }

    public int Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0)               // (2) cola vacía: el consumidor espera
                Monitor.Wait(cerrojo);
            int x = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length; // (3) avanza a la siguiente posición (circular)
            ocupados--;                         // (4) hay un elemento menos en la cola
            Monitor.PulseAll(cerrojo);          // avisa al productor de que hay un hueco libre
            return x;
        }
    }
}

class Ej7
{
    static void Main()
    {
        Cola buffer = new Cola(3);
        long[] suma = new long[2];

        Thread prod = new Thread(() =>
        {
            for (int v = 0; v < 20; v++)
                buffer.Almacenar(v);
        });

        Thread[] cons = new Thread[2];
        for (int k = 0; k < 2; k++)
        {
            int id = k; // copia local para que cada lambda tenga su propio id
            cons[k] = new Thread(() =>
            {
                for (int n = 0; n < 10; n++)
                    suma[id] += buffer.Extraer();
            });
        }

        prod.Start();
        foreach (Thread c in cons)
            c.Start();

        prod.Join();
        foreach (Thread c in cons)
            c.Join();

        Console.WriteLine($"Consumidor 0: {suma[0]} Consumidor 1: {suma[1]} Total: {suma[0] + suma[1]}");
    }
}
