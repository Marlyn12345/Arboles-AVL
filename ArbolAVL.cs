public class ArbolAVL
{
    public Nodo Raiz;

  
    private int ObtenerAltura(Nodo n) => n == null ? 0 : n.Altura;

    
    private int GetFactorEquilibrio(Nodo n) => n == null ? 0 : ObtenerAltura(n.Izquierdo) - ObtenerAltura(n.Derecho);

    
    private Nodo RotarDerecha(Nodo y)
    {
        Nodo x = y.Izquierdo;
        Nodo T2 = x.Derecho;

        x.Derecho = y;
        y.Izquierdo = T2;

        y.Altura = Math.Max(ObtenerAltura(y.Izquierdo), ObtenerAltura(y.Derecho)) + 1;
        x.Altura = Math.Max(ObtenerAltura(x.Izquierdo), ObtenerAltura(x.Derecho)) + 1;

        return x;
    }

    
    private Nodo RotarIzquierda(Nodo x)
    {
        Nodo y = x.Derecho;
        Nodo T2 = y.Izquierdo;

        y.Izquierdo = x;
        x.Derecho = T2;

        x.Altura = Math.Max(ObtenerAltura(x.Izquierdo), ObtenerAltura(x.Derecho)) + 1;
        y.Altura = Math.Max(ObtenerAltura(y.Izquierdo), ObtenerAltura(y.Derecho)) + 1;

        return y;
    }

    public void Insertar(int valor) => Raiz = InsertarNodo(Raiz, valor);

    private Nodo InsertarNodo(Nodo nodo, int valor)
    {
        if (nodo == null) return new Nodo(valor);

        if (valor < nodo.Valor)
            nodo.Izquierdo = InsertarNodo(nodo.Izquierdo, valor);
        else if (valor > nodo.Valor)
            nodo.Derecho = InsertarNodo(nodo.Derecho, valor);
        else
            return nodo; 

        nodo.Altura = 1 + Math.Max(ObtenerAltura(nodo.Izquierdo), ObtenerAltura(nodo.Derecho));

        int fe = GetFactorEquilibrio(nodo);

        
        if (fe > 1 && valor < nodo.Izquierdo.Valor)
            return RotarDerecha(nodo);

        
        if (fe < -1 && valor > nodo.Derecho.Valor)
            return RotarIzquierda(nodo);

        
        if (fe > 1 && valor > nodo.Izquierdo.Valor)
        {
            nodo.Izquierdo = RotarIzquierda(nodo.Izquierdo);
            return RotarDerecha(nodo);
        }

        
        if (fe < -1 && valor < nodo.Derecho.Valor)
        {
            nodo.Derecho = RotarDerecha(nodo.Derecho);
            return RotarIzquierda(nodo);
        }

        return nodo;
    }

   
    public void MostrarArbol(Nodo nodo, string prefijo = "", bool esIzquierdo = true)
    {
        if (nodo == null) return;

        Console.WriteLine(prefijo + (esIzquierdo ? "├── " : "└── ") + nodo.Valor + " (H:" + nodo.Altura + ")");

        MostrarArbol(nodo.Izquierdo, prefijo + (esIzquierdo ? "│   " : "    "), true);
        MostrarArbol(nodo.Derecho, prefijo + (esIzquierdo ? "│   " : "    "), false);
    }
}
