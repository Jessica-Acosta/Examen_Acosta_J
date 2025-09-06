// See https://aka.ms/new-console-template for more information
using Examen_Acosta_J.Clase;
using Examen_Acosta_J.Context;

class Program
{
    static void Main(string[] args)
    {
        bool salir = false;
        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("--- Menú de Gestión de Negocios ---");
            Console.WriteLine("a. Crear Negocio");
            Console.WriteLine("b. Consultar todos los Negocios");
            Console.WriteLine("c. Consultar Negocio por Id");
            Console.WriteLine("d. Modificar Negocio");
            Console.WriteLine("e. Eliminar Negocio");
            Console.WriteLine("f. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion.ToLower())
            {
                case "a":
                    CrearNegocio();
                    break;
                case "b":
                    ConsultarTodos();
                    break;
                case "c":
                    ConsultarPorId();
                    break;
                case "d":
                    ModificarNegocio();
                    break;
                case "e":
                    EliminarNegocio();
                    break;
                case "f":
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
        // Mensaje de despedida
        Console.WriteLine("Gracias por usar el sistema de gestión de negocios.");
        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }

    static void CrearNegocio()
    {
        Console.Clear();
        Console.WriteLine("--- Crear Nuevo Negocio ---");
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Dirección: ");
        string direccion = Console.ReadLine();
        Console.Write("Teléfono: ");
        string telefono = Console.ReadLine();

        DateTime fechaFundacion;
        while (true)
        {
            Console.Write("Fecha de fundación (yyyy-MM-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out fechaFundacion)) break;
            Console.WriteLine("Fecha inválida. Intente de nuevo.");
        }

        decimal ingresosMensuales;
        while (true)
        {
            Console.Write("Ingresos mensuales: ");
            if (decimal.TryParse(Console.ReadLine(), out ingresosMensuales)) break;
            Console.WriteLine("Valor inválido. Intente de nuevo.");
        }

        int numeroEmpleados;
        while (true)
        {
            Console.Write("Número de empleados: ");
            if (int.TryParse(Console.ReadLine(), out numeroEmpleados)) break;
            Console.WriteLine("Valor inválido. Intente de nuevo.");
        }

        Console.Write("Propietario: ");
        string propietario = Console.ReadLine();

        var negocio = new Negocios(nombre, direccion, 
            telefono, fechaFundacion, ingresosMensuales, numeroEmpleados, propietario);
        using var db = new NegociosDbContext();
        db.Negocios.Add(negocio);
        db.SaveChanges();
        Console.WriteLine("Negocio creado exitosamente. Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void ConsultarTodos()
    {
        Console.Clear();
        Console.WriteLine("--- Listado de Negocios ---");
        using var db = new NegociosDbContext();
        var negocios = db.Negocios.ToList();
        if (negocios.Count == 0)
        {
            Console.WriteLine("No hay negocios registrados.");
        }
        else
        {
            foreach (var n in negocios)
            {
                n.MostrarInfo();
                Console.WriteLine("-------------------------------");
            }
        }
        Console.ReadKey();
    }

    static void ConsultarPorId()
    {
        Console.Clear();
        Console.WriteLine("--- Consultar Negocio por Id ---");
        Console.Write("Ingrese el Id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Id inválido.");
            Console.ReadKey();
            return;
        }
        using var db = new NegociosDbContext();
        var negocio = db.Negocios.FirstOrDefault(n => n.Id == id);
        if (negocio != null)
        {
            negocio.MostrarInfo();
        }
        else
        {
            Console.WriteLine("No se encontró ningún negocio con ese Id.");
        }
        Console.ReadKey();
    }

    static void ModificarNegocio()
    {
        Console.Clear();
        Console.WriteLine("--- Modificar Negocio ---");
        Console.Write("Ingrese el Id del negocio a modificar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Id inválido.");
            Console.ReadKey();
            return;
        }
        using var db = new NegociosDbContext();
        var negocio = db.Negocios.FirstOrDefault(n => n.Id == id);
        if (negocio != null)
        {
            Console.WriteLine("Nuevo nombre (actual: {0}):", negocio.Nombre);
            negocio.Nombre = Console.ReadLine();
            Console.WriteLine("Nueva dirección (actual: {0}):", negocio.Direccion);
            negocio.Direccion = Console.ReadLine();
            Console.WriteLine("Nuevo teléfono (actual: {0}):", negocio.Telefono);
            negocio.Telefono = Console.ReadLine();

            DateTime fechaFundacion;
            while (true)
            {
                Console.WriteLine("Nueva fecha de fundación (yyyy-MM-dd) (actual: {0}):", negocio.FechaFundacion.ToShortDateString());
                if (DateTime.TryParse(Console.ReadLine(), out fechaFundacion)) break;
                Console.WriteLine("Fecha inválida. Intente de nuevo.");
            }
            negocio.FechaFundacion = fechaFundacion;

            decimal ingresosMensuales;
            while (true)
            {
                Console.WriteLine("Nuevos ingresos mensuales (actual: {0}):", negocio.IngresosMensuales);
                if (decimal.TryParse(Console.ReadLine(), out ingresosMensuales)) break;
                Console.WriteLine("Valor inválido. Intente de nuevo.");
            }
            negocio.IngresosMensuales = ingresosMensuales;

            int numeroEmpleados;
            while (true)
            {
                Console.WriteLine("Nuevo número de empleados (actual: {0}):", negocio.NumeroEmpleados);
                if (int.TryParse(Console.ReadLine(), out numeroEmpleados)) break;
                Console.WriteLine("Valor inválido. Intente de nuevo.");
            }
            negocio.NumeroEmpleados = numeroEmpleados;

            Console.WriteLine("Nuevo propietario (actual: {0}):", negocio.Propietario);
            negocio.Propietario = Console.ReadLine();

            db.SaveChanges();
            Console.WriteLine("Negocio actualizado exitosamente. Presione cualquier tecla para continuar...");
        }
        else
        {
            Console.WriteLine("No se encontró ningún negocio con ese Id.");
        }
        Console.ReadKey();
    }

    static void EliminarNegocio()
    {
        Console.Clear();
        Console.WriteLine("--- Eliminar Negocio ---");
        Console.Write("Ingrese el Id del negocio a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Id inválido.");
            Console.ReadKey();
            return;
        }
        using var db = new NegociosDbContext();
        var negocio = db.Negocios.FirstOrDefault(n => n.Id == id);
        if (negocio != null)
        {
            db.Negocios.Remove(negocio);
            db.SaveChanges();
            Console.WriteLine("Negocio eliminado exitosamente. Presione cualquier tecla para continuar...");
        }
        else
        {
            Console.WriteLine("No se encontró ningún negocio con ese Id.");
        }
        Console.ReadKey();
    }
}
