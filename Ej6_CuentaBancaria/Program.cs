using System;
using System.Threading;

// Ejercicio 6 - Cuenta bancaria
// Parte A: la cuenta se protege con lock.
// Parte B: Retirar espera con Monitor.Wait si no hay saldo e Ingresar avisa con PulseAll.

// ---------- Parte A ----------
class CuentaSegura
{
    private int saldo;
    private readonly object cerrojo = new object();

    public CuentaSegura(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo { get { lock (cerrojo) { return saldo; } } }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo -= cantidad;
        }
    }
}

// ---------- Parte B ----------
class Cuenta
{
    private int saldo;
    private readonly object cerrojo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo { get { lock (cerrojo) { return saldo; } } }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Ingreso de {cantidad}. Saldo: {saldo}");
            // Despierta a todos los hilos que esperan en Wait para que vuelvan a mirar el saldo
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            // while y no if: al despertar hay que volver a comprobar la condición
            while (saldo < cantidad)
            {
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Quiero retirar {cantidad} pero hay {saldo}. Espero...");
                Monitor.Wait(cerrojo); // suelta el cerrojo y se queda dormido hasta un Pulse
            }
            saldo -= cantidad;
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Retirada de {cantidad}. Saldo: {saldo}");
        }
    }
}

class Ej6
{
    static void ParteA()
    {
        Console.WriteLine("===== PARTE A: cuenta protegida con lock =====");
        for (int r = 1; r <= 3; r++)
        {
            CuentaSegura c = new CuentaSegura(10000);
            Thread ing = new Thread(() => { for (int i = 0; i < 500000; i++) c.Ingresar(10); });
            Thread ret = new Thread(() => { for (int i = 0; i < 500000; i++) c.Retirar(10); });
            ing.Start();
            ret.Start();
            ing.Join();
            ret.Join();
            Console.WriteLine($"Ejecución {r} - Saldo final: {c.Saldo} (esperado 10000)");
        }
        Console.WriteLine();
    }

    static void ParteB()
    {
        Console.WriteLine("===== PARTE B: retirar sin saldo (Wait / PulseAll) =====");
        Cuenta c = new Cuenta(0);

        Thread retira = new Thread(() => c.Retirar(50));
        retira.Name = "Retira";

        Thread ingresa = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                c.Ingresar(10);
            }
        });
        ingresa.Name = "Ingresa";

        retira.Start();
        ingresa.Start();
        retira.Join();
        ingresa.Join();

        Console.WriteLine($"Saldo final: {c.Saldo} (esperado 0)");
    }

    static void Main()
    {
        ParteA();
        ParteB();
    }
}
