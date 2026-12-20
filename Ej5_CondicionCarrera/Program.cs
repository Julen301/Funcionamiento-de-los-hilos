using System;
using System.Threading;

// Ejercicio 5 - Condiciones de carrera
// Se prueban tres contadores: sin proteger, con lock y con Interlocked.

interface IContador
{
    int Valor { get; }
    void Incrementar();
}

// Versión original: Valor++ no es atómico y se pierden incrementos
class Contador : IContador
{
    public int valor;
    public int Valor { get { return valor; } }

    public void Incrementar()
    {
        valor++;
    }
}

// Versión 1 corregida: lock sobre un objeto privado
class ContadorLock : IContador
{
    private int valor;
    private readonly object cerrojo = new object();

    public int Valor { get { lock (cerrojo) { return valor; } } }

    public void Incrementar()
    {
        lock (cerrojo)
        {
            valor++;
        }
    }
}

// Versión 2 corregida: Interlocked.Increment
// Necesita un campo (se pasa por ref), no sirve una propiedad automática
class ContadorInterlocked : IContador
{
    private int valor;

    public int Valor { get { return Volatile.Read(ref valor); } }

    public void Incrementar()
    {
        Interlocked.Increment(ref valor);
    }
}

class Ej5
{
    const int HILOS = 4, VUELTAS = 100000;

    static int Probar(IContador c)
    {
        Thread[] t = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            t[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    c.Incrementar();
            });
            t[i].Start();
        }
        foreach (Thread h in t)
            h.Join();
        return c.Valor;
    }

    static void Main()
    {
        Console.WriteLine($"Esperado: {HILOS * VUELTAS}");
        Console.WriteLine();
        Console.WriteLine("Ejecución   Sin proteger   Con lock   Con Interlocked");

        for (int r = 1; r <= 5; r++)
        {
            int sin = Probar(new Contador());
            int conLock = Probar(new ContadorLock());
            int conInter = Probar(new ContadorInterlocked());
            Console.WriteLine($"{r,9}   {sin,12}   {conLock,8}   {conInter,15}");
        }
    }
}
