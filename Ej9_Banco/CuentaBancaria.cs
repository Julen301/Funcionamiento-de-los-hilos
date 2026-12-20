// Guarda el saldo de una cuenta.
// No lleva lock propio: el Banco bloquea toda la transferencia de una vez
// para que sacar de una cuenta y meter en otra sea una sola operación indivisible.
class CuentaBancaria
{
    public int Numero { get; }
    public int Saldo { get; private set; }

    public CuentaBancaria(int numero, int saldoInicial)
    {
        Numero = numero;
        Saldo = saldoInicial;
    }

    public void Ingreso(int cant)
    {
        Saldo += cant;
    }

    // Devuelve false si no hay saldo suficiente (y no toca el saldo)
    public bool Reintegro(int cant)
    {
        if (Saldo < cant)
            return false;
        Saldo -= cant;
        return true;
    }
}
