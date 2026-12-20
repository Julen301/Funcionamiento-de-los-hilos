using System;
using System.Threading;

// Ejercicio 4 - Estados de un hilo
// Se muestra el ThreadState en cada momento del ciclo de vida del hilo.
// Se añade la línea de la pregunta 3 (IsAlive antes de Start).

class Ej4
{
    static void Main()
    {
        Thread t = new Thread(() => Thread.Sleep(500));

        Console.WriteLine($"(0) IsAlive antes de Start: {t.IsAlive}"); // pregunta 3
        Console.WriteLine($"(1) {t.ThreadState}");

        t.Start();
        Console.WriteLine($"(2) {t.ThreadState}");

        Thread.Sleep(100);
        Console.WriteLine($"(3) {t.ThreadState}");

        t.Join();
        Console.WriteLine($"(4) {t.ThreadState}");
        Console.WriteLine($"(5) {t.IsAlive}");
    }
}
