using System;
using System.Threading;

// Ejercicio 3 - Suma por tramos
// Se suman los números del 1 al 1000 repartiendo el trabajo entre varios hilos.

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin; // tramo [ini, fin)

    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        long suma = 0;
        for (int i = ini; i < fin; i++)
            suma += datos[i];
        Resultado = suma;
    }
}

class Ej3
{
    const int N = 1000;
    const int HILOS = 4; // para la pregunta 2 se cambia a 8

    static void Main()
    {
        // Array con los valores 1, 2, ..., 1000
        int[] datos = new int[N];
        for (int i = 0; i < N; i++)
            datos[i] = i + 1;

        Sumador[] sumadores = new Sumador[HILOS];
        Thread[] hilos = new Thread[HILOS];
        int tamTramo = N / HILOS;

        for (int k = 0; k < HILOS; k++)
        {
            int ini = k * tamTramo;
            // El último tramo llega hasta el final por si N no es divisible entre HILOS
            int fin = (k == HILOS - 1) ? N : ini + tamTramo;
            sumadores[k] = new Sumador(datos, ini, fin);
            hilos[k] = new Thread(sumadores[k].Run);
        }

        foreach (Thread h in hilos)
            h.Start();

        // Sin estos Join, Main podría leer los resultados antes de que estén calculados
        foreach (Thread h in hilos)
            h.Join();

        long total = 0;
        for (int k = 0; k < HILOS; k++)
        {
            Console.WriteLine($"Tramo {k}: {sumadores[k].Resultado}");
            total += sumadores[k].Resultado;
        }

        Console.WriteLine($"Total: {total} (esperado 500500)");
    }
}
