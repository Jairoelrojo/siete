// Cree un diccionario de productos. Antes de agregar un producto, verifique con ContainsKey si la clave ya existe.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<int, string> productos = new Dictionary<int, string>();

        string opcion = ""; 

        while (opcion != "S" && opcion != "s") // se repite mientras no sea "S" o "s"
        {
            Console.Write("Ingrese ID del producto: ");
            int id = int.Parse(Console.ReadLine());

            if (productos.ContainsKey(id))  // Verificar si el ID ya existe en el diccionario  
            {
                Console.WriteLine("Ya existe un producto con ese ID.");
            }
            else
            {
                Console.Write("Ingrese nombre del producto: ");
                string nombre = Console.ReadLine();

                productos.Add(id, nombre);
                Console.WriteLine("Producto agregado correctamente.");
            }

            Console.WriteLine("¿Desea salir? Presione s o S  ");            
            Console.WriteLine("O Presione cualquier otra tecla para continuar): ");
            opcion = Console.ReadLine();
        }

        
        Console.WriteLine("| LISTADO DE PRODUCTOS |");      // Mostrar todos los productos
        foreach (var producto in productos)
        {
            Console.WriteLine("ID: " + producto.Key + ", Nombre: " + producto.Value);
        }
    }
}