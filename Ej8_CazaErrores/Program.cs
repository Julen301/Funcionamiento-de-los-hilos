using System;
using System.Threading;

// Ejercicio 8 - Caza de errores
// Aquí están los cinco programas ya CORREGIDOS. Cada corrección lleva un comentario "CORREGIDO".

// Clase Hilo (como la de los apuntes): escribe su nombre varias veces con una pausa
class Hilo
{
    private readonly string nombre;

    public Hilo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"{nombre} {i}");
            Thread.Sleep(50);
        }
    }
}

// Sumador del ejercicio 3
class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;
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

// ---------- C ----------
class CuentaC
{
    private int saldo;
    private readonly object cerrojo = new object();

    public int Saldo { get { lock (cerrojo) { return saldo; } } }

    public void Ingresar(int c)
    {
        lock (cerrojo)
        {
            saldo += c;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int c)
    {
        lock (cerrojo)
        {
            while (saldo < c)        // CORREGIDO: era un if
                Monitor.Wait(cerrojo);
            saldo -= c;
            if (saldo < 0)
                Console.WriteLine("¡Saldo negativo!");
        }
    }
}

// ---------- D ----------
class AvisoD
{
    private readonly object cerrojo = new object();
    private bool listo;

    public void Avisar()
    {
        lock (cerrojo)               // CORREGIDO: PulseAll tiene que ir dentro del lock
        {
            listo = true;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Esperar()
    {
        lock (cerrojo)
        {
            while (!listo)
                Monitor.Wait(cerrojo);
        }
    }
}

// ---------- E ----------
class ContadorE
{
    public int Valor;
    private readonly object cerrojo = new object(); // CORREGIDO: un único cerrojo compartido

    public void Incrementar()
    {
        lock (cerrojo)               // CORREGIDO: era lock (new object())
        {
            Valor++;
        }
    }
}

class Ej8
{
    static void ErrorA()
    {
        Console.WriteLine("----- A -----");
        Hilo uno = new Hilo("Jamaica");
        Hilo dos = new Hilo("Fiji");
        Thread t1 = new Thread(uno.Run);  // CORREGIDO: se crean hilos y se llama a Start()
        Thread t2 = new Thread(dos.Run);
        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine("Los dos hilos han trabajado a la vez");
    }

    static void ErrorB()
    {
        Console.WriteLine("----- B -----");
        int[] datos = new int[5000000];
        for (int i = 0; i < datos.Length; i++)
            datos[i] = 1;
        Sumador s = new Sumador(datos, 0, datos.Length);
        Thread t = new Thread(s.Run);
        t.Start();
        t.Join();                         // CORREGIDO: esperar al hilo antes de leer el resultado
        Console.WriteLine($"Suma: {s.Resultado} (esperado 5000000)");
    }

    static void ErrorC()
    {
        Console.WriteLine("----- C -----");
        CuentaC cuenta = new CuentaC();
        Thread[] retiran = new Thread[3];
        for (int i = 0; i < 3; i++)
        {
            retiran[i] = new Thread(() => { for (int j = 0; j < 100; j++) cuenta.Retirar(10); });
            retiran[i].Start();
        }
        Thread ingresa = new Thread(() => { for (int j = 0; j < 300; j++) cuenta.Ingresar(10); });
        ingresa.Start();
        foreach (Thread h in retiran) h.Join();
        ingresa.Join();
        Console.WriteLine($"Saldo final: {cuenta.Saldo} (esperado 0, nunca negativo)");
    }

    static void ErrorD()
    {
        Console.WriteLine("----- D -----");
        AvisoD a = new AvisoD();
        Thread espera = new Thread(() =>
        {
            a.Esperar();
            Console.WriteLine("He recibido el aviso");
        });
        espera.Start();
        Thread.Sleep(100);
        a.Avisar();
        espera.Join();
        Console.WriteLine("Sin SynchronizationLockException");
    }

    static void ErrorE()
    {
        Console.WriteLine("----- E -----");
        ContadorE c = new ContadorE();
        Thread[] t = new Thread[4];
        for (int i = 0; i < 4; i++)
        {
            t[i] = new Thread(() => { for (int j = 0; j < 100000; j++) c.Incrementar(); });
            t[i].Start();
        }
        foreach (Thread h in t) h.Join();
        Console.WriteLine($"Esperado: 400000 Obtenido: {c.Valor}");
    }

    static void Main()
    {
        ErrorA();
        ErrorB();
        ErrorC();
        ErrorD();
        ErrorE();
    }
}
