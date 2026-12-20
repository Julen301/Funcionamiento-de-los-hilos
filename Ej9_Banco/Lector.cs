using System;
using System.IO;

// Hilo lector: genera 200 transferencias aleatorias (o las lee de un archivo)
// y las deja en el buffer. Al acabar mete un valor de fin por cada trabajador.
class Lector
{
    public const int NUM_TRANSFERENCIAS = 200;

    private readonly BufferTransacciones buffer;
    private readonly int numTrabajadores;
    private readonly string archivo; // null = generar aleatorias

    public int Generadas { get; private set; }

    public Lector(BufferTransacciones buffer, int numTrabajadores, string archivo = null)
    {
        this.buffer = buffer;
        this.numTrabajadores = numTrabajadores;
        this.archivo = archivo;
    }

    public void Run()
    {
        if (archivo == null)
            Generar();
        else
            LeerArchivo();

        // Un fin para cada trabajador: cada uno consume solo uno y termina
        for (int i = 0; i < numTrabajadores; i++)
            buffer.Almacenar(Transaccion.Fin());
    }

    private void Generar()
    {
        Random rnd = new Random();
        for (int i = 0; i < NUM_TRANSFERENCIAS; i++)
        {
            int origen = rnd.Next(Banco.NUM_CUENTAS);
            int destino;
            do
            {
                destino = rnd.Next(Banco.NUM_CUENTAS);
            } while (destino == origen);
            int cantidad = rnd.Next(1, 601); // entre 1 y 600

            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
            Generadas++;
        }
    }

    // Parte opcional: cada línea del archivo es "origen;destino;cantidad"
    private void LeerArchivo()
    {
        foreach (string linea in File.ReadLines(archivo))
        {
            if (string.IsNullOrWhiteSpace(linea) || linea.StartsWith("#"))
                continue;
            string[] partes = linea.Split(';');
            int origen = int.Parse(partes[0]);
            int destino = int.Parse(partes[1]);
            int cantidad = int.Parse(partes[2]);
            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
            Generadas++;
        }
    }
}
