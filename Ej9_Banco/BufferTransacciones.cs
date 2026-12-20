using System.Threading;

// Cola circular monitorizada (la Cola del ejercicio 7, ahora guarda Transaccion).
class BufferTransacciones
{
    private readonly Transaccion[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public BufferTransacciones(int tam)
    {
        datos = new Transaccion[tam];
    }

    public void Almacenar(Transaccion t)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)
                Monitor.Wait(cerrojo);
            datos[sigEnt] = t;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;
            Monitor.PulseAll(cerrojo);
        }
    }

    public Transaccion Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0)
                Monitor.Wait(cerrojo);
            Transaccion t = datos[sigSal];
            datos[sigSal] = null;
            sigSal = (sigSal + 1) % datos.Length;
            ocupados--;
            Monitor.PulseAll(cerrojo);
            return t;
        }
    }
}
