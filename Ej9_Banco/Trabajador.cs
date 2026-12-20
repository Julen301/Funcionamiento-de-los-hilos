using System;
using System.Threading;

// Hilo trabajador: saca transferencias del buffer y las pasa a Banco.Transferir
// hasta que encuentra el valor de fin.
class Trabajador
{
    private readonly BufferTransacciones buffer;
    private readonly Banco banco;

    public int Procesadas { get; private set; }

    public Trabajador(BufferTransacciones buffer, Banco banco)
    {
        this.buffer = buffer;
        this.banco = banco;
    }

    public void Run()
    {
        while (true)
        {
            Transaccion t = buffer.Extraer();
            if (t.EsFin)
                break;
            banco.Transferir(t);
            Procesadas++;
        }
        Console.WriteLine($"{Thread.CurrentThread.Name} termina. Ha procesado {Procesadas} transferencias.");
    }
}
