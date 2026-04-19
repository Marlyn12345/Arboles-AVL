class Program
{
    static void Main(string[] args)
    {
        ArbolAVL arbol = new ArbolAVL();
        bool continuar = true;

        Console.WriteLine("     Árbol AVL Interactivo      ");

        while (continuar)
        {
            Console.WriteLine("\nOpciones: [1] Insertar [2] Ver Árbol [3] Salir");
            Console.Write("Selecciona: ");
            string opc = Console.ReadLine();

            switch (opc)
            {
                case "1":
                    Console.Write("Ingresa un número entero: ");
                    if (int.TryParse(Console.ReadLine(), out int val))
                    {
                        arbol.Insertar(val);
                        Console.WriteLine($"Nodo {val} insertado.");
                    }
                    break;
                case "2":
                    Console.WriteLine("\nEstructura actual del Árbol (H = Altura):");
                    arbol.MostrarArbol(arbol.Raiz);
                    break;
                case "3":
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }
}

