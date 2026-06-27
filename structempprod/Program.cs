using System;

// ENUMERACIONES
enum Departamento { Sistemas, Ventas, Contabilidad, Gerencia }
enum Categoria { Electronica, Oficina, Alimentos, Otros }

// ESTRUCTURAS
struct Empleado
{
    public int Id;
    public string Nombre;
    public double Salario;
    public Departamento Departamento;
}

struct Producto
{
    public int Codigo;
    public string Nombre;
    public double Precio;
    public Categoria Categoria;
}

class Program
{
    static Empleado empleado = new Empleado();
    static Producto producto = new Producto();
    static bool hayEmpleado = false;
    static bool hayProducto = false;

    static void Main()
    {
        int op;
        do
        {
            Console.WriteLine("\n===== MENÚ =====");
            Console.WriteLine("1. Registrar Empleado");
            Console.WriteLine("2. Registrar Producto");
            Console.WriteLine("3. Ver Empleado");
            Console.WriteLine("4. Ver Producto");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    Console.Write("ID: "); empleado.Id = int.Parse(Console.ReadLine());
                    Console.Write("Nombre: "); empleado.Nombre = Console.ReadLine();
                    Console.Write("Salario: "); empleado.Salario = double.Parse(Console.ReadLine());
                    Console.WriteLine("Departamento (0=Sistemas 1=Ventas 2=Contabilidad 3=Gerencia):");
                    Console.Write("Opción: "); empleado.Departamento = (Departamento)int.Parse(Console.ReadLine());
                    hayEmpleado = true;
                    Console.WriteLine("Empleado registrado.");
                    break;

                case 2:
                    Console.Write("Código: "); producto.Codigo = int.Parse(Console.ReadLine());
                    Console.Write("Nombre: "); producto.Nombre = Console.ReadLine();
                    Console.Write("Precio: "); producto.Precio = double.Parse(Console.ReadLine());
                    Console.WriteLine("Categoría (0=Electronica 1=Oficina 2=Alimentos 3=Otros):");
                    Console.Write("Opción: "); producto.Categoria = (Categoria)int.Parse(Console.ReadLine());
                    hayProducto = true;
                    Console.WriteLine("Producto registrado.");
                    break;

                case 3:
                    if (hayEmpleado)
                    {
                        Console.WriteLine("\n-- EMPLEADO --");
                        Console.WriteLine("ID          : " + empleado.Id);
                        Console.WriteLine("Nombre      : " + empleado.Nombre);
                        Console.WriteLine("Salario     : " + empleado.Salario);
                        Console.WriteLine("Departamento: " + empleado.Departamento);
                    }
                    else
                        Console.WriteLine("No hay empleado registrado.");
                    break;

                case 4:
                    if (hayProducto)
                    {
                        Console.WriteLine("\n-- PRODUCTO --");
                        Console.WriteLine("Código    : " + producto.Codigo);
                        Console.WriteLine("Nombre    : " + producto.Nombre);
                        Console.WriteLine("Precio    : " + producto.Precio);
                        Console.WriteLine("Categoría : " + producto.Categoria);
                    }
                    else
                        Console.WriteLine("No hay producto registrado.");
                    break;

                case 0:
                    Console.WriteLine("Hasta luego.");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (op != 0);
    }
}
