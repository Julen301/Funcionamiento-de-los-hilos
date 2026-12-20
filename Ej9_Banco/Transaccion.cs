// Datos de una transferencia: cuenta de origen, cuenta de destino y cantidad.
class Transaccion
{
    public int Origen { get; }
    public int Destino { get; }
    public int Cantidad { get; }

    public Transaccion(int origen, int destino, int cantidad)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
    }

    // Valor especial que indica a un trabajador que ya no quedan transferencias
    public static Transaccion Fin()
    {
        return new Transaccion(-1, -1, 0);
    }

    public bool EsFin
    {
        get { return Origen == -1; }
    }

    public override string ToString()
    {
        return $"{Origen} -> {Destino} ({Cantidad} €)";
    }
}
