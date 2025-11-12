using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioT3
{
    class Program
    {
        static void Main()
        {
            const int tamaño = 5;
            string[] nombres = new string[tamaño];
            int[] cantidades = new int[tamaño];
            double[] precios = new double[tamaño];
            int contador = 0;
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("Sistema Básico de Ventas");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Listar productos y total de venta");
                Console.WriteLine("3. Buscar producto por nombre");
                Console.WriteLine("4. Modificar precio de un producto");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        if (contador < tamaño)
                        {
                            Console.Write("Nombre del producto: ");
                            nombres[contador] = Console.ReadLine();
                            Console.Write("Cantidad vendida: ");
                            cantidades[contador] = int.Parse(Console.ReadLine());
                            Console.Write("Precio unitario: ");
                            precios[contador] = double.Parse(Console.ReadLine());
                            contador++;
                            Console.WriteLine("Producto registrado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("No se pueden registrar más productos (máximo 5).");
                        }
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case 2:
                        double total = 0;
                        Console.WriteLine("\n=== Productos Registrados ===");
                        for (int i = 0; i < contador; i++)

                        {
                            double subtotal = cantidades[i] * precios[i];
                            Console.WriteLine("Producto: " + nombres[i]);
                            Console.WriteLine("Cantidad: " + cantidades[i]);
                            Console.WriteLine("Precio Unitario: " + precios[i]);
                            Console.WriteLine("Subtotal: " + subtotal);
                            Console.WriteLine("---------------------------");
                            total += subtotal;
                        }
                        Console.WriteLine("Total General de la venta: " + total);
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Write("Ingrese el nombre del producto a buscar: ");
                        string buscar = Console.ReadLine();
                        bool encontrado = false;
                        for (int i = 0; i < contador; i++)
                        {
                            if (nombres[i] == buscar)
                            {
                                double subtotal = cantidades[i] * precios[i];
                                Console.WriteLine("Producto: " + nombres[i]);
                                Console.WriteLine("Cantidad: " + cantidades[i]);
                                Console.WriteLine("Precio Unitario: " + precios[i]);
                                Console.WriteLine("Subtotal: " + subtotal);
                                encontrado = true;
                                break;
                            }
                        }
                        if (!encontrado)
                        {
                            Console.WriteLine("Producto no encontrado.");
                        }
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case 4:
                        Console.Write("Ingrese el nombre del producto para modificar el precio: ");
                        string modificar = Console.ReadLine();
                        bool modificado = false;
                        for (int i = 0; i < contador; i++)
                        {
                            if (nombres[i] == modificar)
                            {
                                Console.Write("Ingrese el nuevo precio: ");
                                precios[i] = double.Parse(Console.ReadLine());
                                Console.WriteLine("Precio actualizado correctamente.");
                                modificado = true;
                                break;
                            }
                        }
                        if (!modificado)
                        {
                            Console.WriteLine("Producto no encontrado.");
                        }
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (opcion != 5);
        }
    }
}
