namespace EspacioCalculadora;

class Calculadora
{
    private int dato;
    public int Resultado
    {
        get => dato;
    }

    public int sumar(int numero)
    {
        return dato = dato + numero;
    }
    public int restar(int numero)
    {
        return dato = dato - numero;
    }

    public int multiplicar(int numero)
    {
        return dato = dato * numero;
    }
    public int dividir(int numero)
    {
        return dato = dato / numero;
    }
    void limpiar()
    {
        dato = 0;
    }
}
