using Ejercicio1;
using System;
using System.Globalization;
using static Ejercicio1.Excepciones;

internal class Program
{
    private static Banco _sistema;

    static void Main(string[] args)
    {
        _sistema = new Banco();

        bool activo = true;

        while (activo)
        {
            Console.Clear();
            Console.WriteLine("=== GESTIÓN BANCARIA ===");
            Console.WriteLine($"Institución: {_sistema.Nombre}");
            Console.WriteLine();
            MostrarOpciones();

            try
            {
                int entrada = LeerEntero("Seleccione una opción: ");
                activo = Ejecutar(entrada);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n⚠ Error: {ex.Message}");
                Pausa();
            }
        }
    }

    // ==========================================================================================
    // MENÚ GENERAL
    // ==========================================================================================

    private static void MostrarOpciones()
    {
        string[] menu =
        {
            "1) Alta de Cliente",
            "2) Actualizar información de Cliente",
            "3) Borrar Cliente",

            "4) Apertura Cuenta Ahorros",
            "5) Apertura Cuenta Corriente",
            "6) Cambiar Titular de Cuenta",
            "7) Cerrar Cuenta Bancaria",

            "8) Depósito",
            "9) Extracción",
            "10) Consulta de Saldo",

            "11) Listar Clientes",
            "12) Finalizar Programa"
        };

        foreach (var item in menu)
            Console.WriteLine(item);
        Console.WriteLine();
    }

    private static bool Ejecutar(int opcion)
    {
        switch (opcion)
        {
            case 1: AltaCliente(); break;
            case 2: EditarCliente(); break;
            case 3: BorrarCliente(); break;

            case 4: AbrirCajaAhorro(); break;
            case 5: AbrirCuentaCorriente(); break;
            case 6: CambiarTitular(); break;
            case 7: CerrarCuenta(); break;

            case 8: HacerDeposito(); break;
            case 9: HacerRetiro(); break;
            case 10: RevisarSaldo(); break;

            case 11: VerClientes(); break;

            case 12:
                Console.WriteLine("\nGracias por utilizar el sistema. ¡Hasta luego!");
                return false;

            default:
                Console.WriteLine("Opción inválida.");
                break;
        }

        Pausa();
        return true;
    }

    // ==========================================================================================
    // UTILIDADES
    // ==========================================================================================

    private static int LeerEntero(string mensaje)
    {
        Console.Write(mensaje);

        if (!int.TryParse(Console.ReadLine(), out int valor))
            throw new DatosInvalidosException("Debe ingresar un número entero válido.");

        return valor;
    }

    private static decimal LeerDecimal(string mensaje)
    {
        Console.Write(mensaje);

        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor))
            throw new DatosInvalidosException("Debe ingresar un valor numérico válido.");

        return valor;
    }

    private static void Pausa()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    // ==========================================================================================
    // CLIENTES
    // ==========================================================================================

    private static void AltaCliente()
    {
        Console.WriteLine("\n--- REGISTRO DE CLIENTE ---");

        int dni = LeerEntero("DNI: ");
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Apellido: ");
        string apellido = Console.ReadLine();

        int telefono = LeerEntero("Teléfono: ");

        Console.Write("Email: ");
        string mail = Console.ReadLine();

        Console.WriteLine("Fecha de nacimiento:");
        int dia = LeerEntero("Día: ");
        int mes = LeerEntero("Mes: ");
        int año = LeerEntero("Año: ");

        string fecha = $"{dia}/{mes}/{año}";

        _sistema.CrearCliente(dni, nombre, apellido, telefono, mail, fecha);

        Console.WriteLine("\n✔ Cliente creado con éxito.");
    }

    private static void EditarCliente()
    {
        Console.WriteLine("\n--- EDICIÓN DE CLIENTE ---");

        int dni = LeerEntero("Ingrese DNI del cliente: ");
        var persona = _sistema.BuscarCliente(dni);

        Console.Write("Nuevo Nombre: ");
        persona.Nombre = Console.ReadLine();

        Console.Write("Nuevo Apellido: ");
        persona.Apellido = Console.ReadLine();

        persona.Telefono = LeerEntero("Nuevo Teléfono: ");

        Console.Write("Nuevo Email: ");
        persona.Email = Console.ReadLine();

        Console.WriteLine("Nueva Fecha de nacimiento:");
        int d = LeerEntero("Día: ");
        int m = LeerEntero("Mes: ");
        int a = LeerEntero("Año: ");

        persona.FechaNacimiento = $"{d}/{m}/{a}";

        Console.WriteLine("\n✔ Cliente modificado.");
    }

    private static void BorrarCliente()
    {
        Console.WriteLine("\n--- ELIMINACIÓN DE CLIENTE ---");

        int dni = LeerEntero("DNI del cliente: ");

        _sistema.EliminarCliente(dni);

        Console.WriteLine("\n✔ Cliente eliminado.");
    }

    // ==========================================================================================
    // CUENTAS
    // ==========================================================================================

    private static void AbrirCajaAhorro()
    {
        Console.WriteLine("\n--- APERTURA CAJA DE AHORRO ---");

        Console.Write("DNI del titular: ");
        string id = Console.ReadLine();

        _sistema.CrearCuentaAhorros(id);

        Console.WriteLine("\n✔ Caja de ahorro creada.");
    }

    private static void AbrirCuentaCorriente()
    {
        Console.WriteLine("\n--- APERTURA CUENTA CORRIENTE ---");

        Console.Write("DNI del titular: ");
        string id = Console.ReadLine();

        _sistema.CrearCuentaCorriente(id);

        Console.WriteLine("\n✔ Cuenta corriente creada.");
    }

    private static void CambiarTitular()
    {
        Console.WriteLine("\n--- CAMBIO DE TITULAR ---");

        Console.Write("DNI titular actual: ");
        string dniActual = Console.ReadLine();

        var cuenta = _sistema.ObtenerCuenta(dniActual);

        if (cuenta.Titular.Dni != int.Parse(dniActual))
            throw new Exception($"El DNI {dniActual} no coincide con la cuenta.");

        Console.Write("DNI nuevo titular: ");
        string dniNuevo = Console.ReadLine();

        var nuevoCliente = _sistema.BuscarCliente(int.Parse(dniNuevo));

        bool yaTieneCuenta = _sistema.BuscarCuentaPorDni(dniNuevo);

        if (yaTieneCuenta)
            throw new Exception("El nuevo titular ya posee una cuenta.");

        _sistema.EliminarCuenta(dniActual);

        if (cuenta.ObtenerTipoCuenta() == "Cuenta de Ahorro")
            _sistema.CrearCuentaAhorros(dniNuevo);

        if (cuenta.ObtenerTipoCuenta() == "Cuenta Corriente")
            _sistema.CrearCuentaCorriente(dniNuevo);

        Console.WriteLine("\n✔ Titular actualizado.");
    }

    private static void CerrarCuenta()
    {
        Console.WriteLine("\n--- CERRADO DE CUENTA ---");

        Console.Write("DNI titular: ");
        string dni = Console.ReadLine();

        _sistema.EliminarCuenta(dni);

        Console.WriteLine("\n✔ Cuenta eliminada.");
    }

    // ==========================================================================================
    // TRANSACCIONES
    // ==========================================================================================

    private static void HacerDeposito()
    {
        Console.WriteLine("\n--- DEPÓSITO ---");

        Console.Write("Código de cuenta: ");
        string id = Console.ReadLine();

        decimal monto = LeerDecimal("Monto a depositar: $");

        _sistema.RealizarDeposito(id, monto);

        Console.WriteLine("\n✔ Depósito realizado.");
    }

    private static void HacerRetiro()
    {
        Console.WriteLine("\n--- RETIRO ---");

        Console.Write("Código de cuenta: ");
        string id = Console.ReadLine();

        decimal monto = LeerDecimal("Monto a retirar: $");

        _sistema.RealizarRetiro(id, monto);

        Console.WriteLine("\n✔ Retiro efectuado.");
    }

    private static void RevisarSaldo()
    {
        Console.WriteLine("\n--- CONSULTA DE SALDO ---");

        Console.Write("Código de cuenta: ");
        string id = Console.ReadLine();

        var cuenta = _sistema.ObtenerCuenta(id);
        decimal saldo = _sistema.ConsultarSaldo(id);

        Console.WriteLine($"Tipo: {cuenta.ObtenerTipoCuenta()}");
        Console.WriteLine($"Titular: {cuenta.Titular}");
        Console.WriteLine($"Saldo: ${saldo:N2}");

        if (cuenta is CuentaCorriente cc)
            Console.WriteLine($"Saldo disponible: ${cc.ObtenerSaldoDisponible():N2}");
    }

    // ==========================================================================================
    // LISTADOS
    // ==========================================================================================

    private static void VerClientes()
    {
        Console.WriteLine("\n--- CLIENTES REGISTRADOS ---");

        var lista = _sistema.ObtenerTodasLosClientes();

        if (lista.Count == 0)
        {
            Console.WriteLine("No hay clientes cargados.");
            return;
        }

        foreach (var c in lista)
        {
            Console.WriteLine($"DNI: {c.Dni}");
            Console.WriteLine($"Nombre Completo: {c.Nombre} {c.Apellido}");
            Console.WriteLine($"Teléfono: {c.Telefono}");
            Console.WriteLine($"Email: {c.Email}");
            Console.WriteLine($"Nacimiento: {c.FechaNacimiento}");
            Console.WriteLine(new string('-', 32));
        }
    }
}