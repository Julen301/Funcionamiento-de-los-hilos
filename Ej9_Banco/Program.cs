using System;
using System.Threading;

// Ejercicio 9 - Proyecto: transacciones bancarias
// Uso: dotnet run                       -> transferencias aleatorias
//      dotnet run -- transferencias.txt -> transferencias leídas del archivo (opcional)

class Program
{
    const int NUM_TRABAJADORES = 3;
    const int TAM_BUFFER = 10;

    static void Main(string[] args)
    {
        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones(TAM_BUFFER);

        string archivo = args.Length > 0 ? args[0] : null;
        Lector lector = new Lector(buffer, NUM_TRABAJADORES, archivo);
        Thread hiloLector = new Thread(lector.Run);
        hiloLector.Name = "Lector";

        Thread[] hilosTrab = new Thread[NUM_TRABAJADORES];
        for (int i = 0; i < NUM_TRABAJADORES; i++)
        {
            Trabajador tr = new Trabajador(buffer, banco);
            hilosTrab[i] = new Thread(tr.Run);
            hilosTrab[i].Name = $"Trabajador {i + 1}";
        }

        hiloLector.Start();
        foreach (Thread h in hilosTrab)
            h.Start();

        hiloLector.Join();
        foreach (Thread h in hilosTrab)
            h.Join();

        Console.WriteLine();
        Console.WriteLine("Saldos finales:");
        for (int i = 0; i < Banco.NUM_CUENTAS; i++)
            Console.WriteLine($"  Cuenta {i}: {banco.SaldoDe(i),5} €");

        int total = banco.SaldoTotal();
        int aplicadas = banco.Aplicadas;
        int rechazadas = banco.Rechazadas;

        Console.WriteLine();
        Console.WriteLine($"Suma de saldos: {total} (debe ser {Banco.NUM_CUENTAS * Banco.SALDO_INICIAL}) -> {(total == Banco.NUM_CUENTAS * Banco.SALDO_INICIAL ? "OK" : "ERROR")}");
        Console.WriteLine($"Aplicadas: {aplicadas}  Rechazadas: {rechazadas}  Total: {aplicadas + rechazadas} (debe ser {lector.Generadas}) -> {(aplicadas + rechazadas == lector.Generadas ? "OK" : "ERROR")}");
    }
}
