    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_2
{
    namespace SistemaDeVentas
    {
        class Producto
        {
            public string nombre;
            public int cantidadVendida;
            public double precioUnitario;
            public double subtotal;
        }
        internal class Program
        {
            static Producto[] productos = new Producto[5];
            static int contadorProductos = 0;
            static void Main(string[] args)
            {
                int opcion = 0;
                do
                {
                    Console.WriteLine("--- SISTEMA DE VENTAS ---");
                    Console.WriteLine("1. Registrar producto");
                    Console.WriteLine("2. Listar productos y Total");
                    Console.WriteLine("3. Buscar producto");
                    Console.WriteLine("4. Modificar precio");
                    Console.WriteLine("5. Salir");
                    Console.Write("Elige una opción: ");
                    opcion = int.Parse(Console.ReadLine());
                    switch (opcion)
                    {
                        case 1:
                            RegistrarProducto();
                            break;
                        case 2:
                            ListarProductos();
                            break;
                        case 3:
                            BuscarProducto();
                            break;
                        case 4:
                            ModificarPrecio();
                            break;
                        case 5:
                            Console.WriteLine("Saliendo del sistema...");
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }

                } while (opcion != 5);
            }
            static void RegistrarProducto()
            {
                if (contadorProductos >= 5)
                {
                    Console.WriteLine("Error: Ya no se pueden registrar más productos. (Límite 5)");
                }
                else
                {
                    Producto p = new Producto();

                    Console.Write("Nombre del producto: ");
                    p.nombre = Console.ReadLine();

                    Console.Write("Cantidad vendida: ");
                    p.cantidadVendida = int.Parse(Console.ReadLine());

                    Console.Write("Precio unitario: ");
                    p.precioUnitario = double.Parse(Console.ReadLine());

                    p.subtotal = p.cantidadVendida * p.precioUnitario;

                    productos[contadorProductos] = p;
                    contadorProductos++;

                    Console.WriteLine("¡Producto registrado exitosamente!");
                }
            }
            static void ListarProductos()
            {
                if (contadorProductos == 0)
                {
                    Console.WriteLine("No hay productos registrados para mostrar.");
                }
                else
                {
                    Console.WriteLine("--- LISTA DE PRODUCTOS ---");
                    double totalGeneral = 0;

                    for (int i = 0; i < contadorProductos; i++)
                    {
                        Producto p = productos[i];
                        Console.WriteLine("Producto: " + p.nombre);
                        Console.WriteLine("  Cantidad: " + p.cantidadVendida);
                        Console.WriteLine("  Precio U.: " + p.precioUnitario);
                        Console.WriteLine("  Subtotal: " + p.subtotal);
                        Console.WriteLine("--------------------");
                        totalGeneral = totalGeneral + p.subtotal;
                    }

                    Console.WriteLine("TOTAL GENERAL DE LA VENTA: " + totalGeneral);
                }
            }
            static void BuscarProducto()
            {
                if (contadorProductos == 0)
                {
                    Console.WriteLine("No hay productos registrados.");
                }
                else
                {
                    Console.Write("¿Qué producto deseas buscar? (Nombre exacto): ");
                    string nombreBuscar = Console.ReadLine();
                    bool encontrado = false;

                    for (int i = 0; i < contadorProductos; i++)
                    {
                        Producto p = productos[i];

                        if (p.nombre == nombreBuscar)
                        {
                            Console.WriteLine("¡Producto encontrado!");
                            Console.WriteLine("  Nombre: " + p.nombre);
                            Console.WriteLine("  Cantidad: " + p.cantidadVendida);
                            Console.WriteLine("  Precio U.: " + p.precioUnitario);
                            Console.WriteLine("  Subtotal: " + p.subtotal);
                            encontrado = true;
                            break;
                        }
                    }
                    if (!encontrado)
                    {
                        Console.WriteLine("El producto '" + nombreBuscar + "' no se encontró.");
                    }
                }
            }
            static void ModificarPrecio()
            {
                if (contadorProductos == 0)
                {
                    Console.WriteLine("No hay productos registrados.");
                }
                else
                {
                    Console.Write("¿De qué producto quieres modificar el precio? (Nombre exacto): ");
                    string nombreModificar = Console.ReadLine();
                    bool encontrado = false;

                    for (int i = 0; i < contadorProductos; i++)
                    {
                        Producto p = productos[i];

                        if (p.nombre == nombreModificar)
                        {
                            Console.WriteLine("Precio actual: " + p.precioUnitario);
                            Console.Write("Ingresa el nuevo precio: ");

                            double nuevoPrecio = double.Parse(Console.ReadLine());

                            p.precioUnitario = nuevoPrecio;
                            p.subtotal = p.cantidadVendida * p.precioUnitario;

                            Console.WriteLine("¡Precio actualizado! El nuevo subtotal es: " + p.subtotal);
                            encontrado = true;
                            break;
                        }
                    }
                    if (!encontrado)
                    {
                        Console.WriteLine("El producto '" + nombreModificar + "' no se encontró.");
                    }
                }
            }
        }
    }
}

