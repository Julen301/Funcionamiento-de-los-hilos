// Tiene 5 cuentas con 1000 euros cada una y hace las transferencias entre ellas.
class Banco
{
    public const int NUM_CUENTAS = 5;
    public const int SALDO_INICIAL = 1000;

    private readonly CuentaBancaria[] cuentas = new CuentaBancaria[NUM_CUENTAS];
    private readonly object cerrojo = new object();
    private int aplicadas;
    private int rechazadas;

    public Banco()
    {
        for (int i = 0; i < NUM_CUENTAS; i++)
            cuentas[i] = new CuentaBancaria(i, SALDO_INICIAL);
    }

    // Toda la transferencia va dentro del mismo lock: ningún otro hilo puede ver
    // el dinero "a medio camino" (ya sacado del origen y todavía no ingresado en el destino).
    // Al usar un único cerrojo para todo el banco no puede haber interbloqueo.
    public bool Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            if (!cuentas[t.Origen].Reintegro(t.Cantidad))
            {
                rechazadas++;
                return false;
            }
            cuentas[t.Destino].Ingreso(t.Cantidad);
            aplicadas++;
            return true;
        }
    }

    public int Aplicadas { get { lock (cerrojo) { return aplicadas; } } }
    public int Rechazadas { get { lock (cerrojo) { return rechazadas; } } }

    public int SaldoDe(int cuenta)
    {
        lock (cerrojo) { return cuentas[cuenta].Saldo; }
    }

    public int SaldoTotal()
    {
        lock (cerrojo)
        {
            int total = 0;
            foreach (CuentaBancaria c in cuentas)
                total += c.Saldo;
            return total;
        }
    }
}
