using System;
using System.Collections.Generic;

class CatalogoRevistas
{
    // Lista que almacena los títulos de las revistas
    private List<string> revistas;

    public CatalogoRevistas()
    {
        revistas = new List<string>();
    }

    // Método para agregar títulos al catálogo
    public void AgregarRevista(string titulo)
    {
        revistas.Add(titulo);
    }

    // Método iterativo para buscar un título en el catálogo
    public bool BuscarRevistaIterativa(string titulo)
    {
        for (int i = 0; i < revistas.Count; i++)
        {
            if (revistas[i].Equals(titulo, StringComparison.OrdinalIgnoreCase))
            {
                return true; // Encontrado
            }
        }
        return false; // No encontrado
    }

    // Método recursivo para buscar un título en el catálogo
    public bool BuscarRevistaRecursiva(string titulo, int indice = 0)
    {
        if (indice >= revistas.Count) return false; // Caso base: no encontrado
        if (revistas[indice].Equals(titulo, StringComparison.OrdinalIgnoreCase)) return true; // Encontrado
        return BuscarRevistaRecursiva(titulo, indice + 1); // Llamada recursiva
    }

    // Menú interactivo para el usuario
    public void MostrarMenu()
    {
        while (true)
        {
            Console.WriteLine("\n----- Catálogo de Revistas -----");
            Console.WriteLine("1. Buscar título (iterativo)");
            Console.WriteLine("2. Buscar título (recursivo)");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            if (opcion == "3")
            {
                Console.WriteLine("Saliendo del programa...");
                break;
            }

            Console.Write("Ingrese el título de la revista a buscar: ");
            string tituloBuscado = Console.ReadLine();

            bool encontrado = false;
            if (opcion == "1")
            {
                encontrado = BuscarRevistaIterativa(tituloBuscado);
            }
            else if (opcion == "2")
            {
                encontrado = BuscarRevistaRecursiva(tituloBuscado);
            }
            else
            {
                Console.WriteLine("Opción no válida.");
                continue;
            }

            if (encontrado)
            {
                Console.WriteLine("Encontrado");
            }
            else
            {
                Console.WriteLine("No encontrado");
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        CatalogoRevistas catalogo = new CatalogoRevistas();

        // Agregar al menos 10 títulos de revistas
        catalogo.AgregarRevista("Tecnología Hoy");
        catalogo.AgregarRevista("Innovación Científica");
        catalogo.AgregarRevista("Revista de Programación");
        catalogo.AgregarRevista("Salud y Bienestar");
        catalogo.AgregarRevista("Negocios Internacionales");
        catalogo.AgregarRevista("Ciencia y Educación");
        catalogo.AgregarRevista("Arte Contemporáneo");
        catalogo.AgregarRevista("Historia Universal");
        catalogo.AgregarRevista("Economía Global");
        catalogo.AgregarRevista("Revista Tecnológica Avanzada");

        // Iniciar menú interactivo
        catalogo.MostrarMenu();
    }
}
