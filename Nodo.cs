using System;

public class Nodo
{
    public int Valor;
    public Nodo Izquierdo, Derecho;
    public int Altura;

    public Nodo(int d)
    {
        Valor = d;
        Altura = 1;
    }
}
