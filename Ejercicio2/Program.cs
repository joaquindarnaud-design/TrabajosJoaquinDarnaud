using System;
using System.Globalization;

namespace Ejercicio2
{
    internal class Program
    {
        static RepositorioCable repo = new RepositorioCable();

        static void Main(string[] args)
        {
            SeedDemoData(); 
            bool salir = false;

            while (!salir)
            {
                MostrarPanel();
                int opcion = LeerEntero("Ingrese opción: ");
                Console.WriteLine();
                switch (opcion)
                {
                    case 1: MostrarPaquetesDetallados(); break;
                    case 2: MostrarContratos(); break;
                    case 3: Console.WriteLine($"Ingresos mensuales: ${repo.CalcularIngresosMensuales():N2}"); break;
                    case 4: MostrarPaqueteTop(); break;
                    case 5: MostrarSeriesPorPuntaje(); break;
                    case 0: salir = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.WriteLine("Saliendo... gracias.");
        }

        static void MostrarPanel()
        {
            Console.WriteLine("=== PORTAL DE CABLE - Ejercicio2 ===");
            Console.WriteLine("1. Ver paquetes (con detalles)");
            Console.WriteLine("2. Ver contratos");
            Console.WriteLine("3. Ver ingresos totales");
            Console.WriteLine("4. Paquete más contratado");
            Console.WriteLine("5. Series con puntaje > 3.5");
            Console.WriteLine("0. Salir");
        }

        static int LeerEntero(string prompt)
        {
            Console.Write(prompt);
            int value;
            if (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Valor inválido, asumo 0.");
                return 0;
            }
            return value;
        }

        static void MostrarPaquetesDetallados()
        {
            if (repo.Paquetes.Count == 0)
            {
                Console.WriteLine("No hay paquetes disponibles.");
                return;
            }

            foreach (var p in repo.Paquetes)
            {
                Console.WriteLine(p);
                foreach (var ch in p.CanalesIncluidos)
                {
                    Console.WriteLine("  Canal: " + ch.Titulo);
                    foreach (var s in ch.Contenido)
                    {
                        Console.WriteLine($"    - {s.Titulo} (Puntaje: {s.Puntaje})");
                        foreach (var ep in s.Episodios)
                        {
                            Console.WriteLine($"       * {ep}");
                        }
                    }
                }
                Console.WriteLine();
            }
        }

        static void MostrarContratos()
        {
            if (repo.Contratos.Count == 0)
            {
                Console.WriteLine("No hay contratos registrados.");
                return;
            }

            foreach (var c in repo.Contratos)
            {
                Console.WriteLine(c);
            }
        }

        static void MostrarPaqueteTop()
        {
            var top = repo.ObtenerPaqueteTop();
            if (top == null)
            {
                Console.WriteLine("Aún no hay ventas.");
                return;
            }
            Console.WriteLine("Paquete líder: " + top.Nombre);
            Console.WriteLine("Canales incluidos:");
            foreach (var ch in top.CanalesIncluidos)
                Console.WriteLine(" - " + ch.Titulo);
        }

        static void MostrarSeriesPorPuntaje()
        {
            double umbral = 3.5;
            var lista = repo.FiltrarSeriesPorPuntaje(umbral);
            Console.WriteLine($"Series con puntaje > {umbral}:");
            if (lista.Count == 0)
                Console.WriteLine("  Ninguna cumple el criterio.");
            else
                lista.ForEach(s => Console.WriteLine("  " + s));
        }

        static void SeedDemoData()
        {
            var ch1 = new Canal { Titulo = "Canal A" };
            var ch2 = new Canal { Titulo = "Canal B" };

            var s1 = new Serie { Titulo = "Serie X", Temporadas = 2, Puntaje = 4.1 };
            s1.Episodios.Add(new Episodio { Titulo = "Ep1", DuracionMinutos = 40 });
            s1.Episodios.Add(new Episodio { Titulo = "Ep2", DuracionMinutos = 42 });

            var s2 = new Serie { Titulo = "Serie Y", Temporadas = 1, Puntaje = 3.2 };
            s2.Episodios.Add(new Episodio { Titulo = "E1", DuracionMinutos = 25 });

            ch1.Contenido.Add(s1);
            ch2.Contenido.Add(s2);

            var paquete1 = new Paquete { Nombre = "Basico", TarifaBase = 100m };
            paquete1.CanalesIncluidos.Add(ch1);

            var paquete2 = new Paquete { Nombre = "PremiumPlus", TarifaBase = 200m, Premium = true };
            paquete2.CanalesIncluidos.Add(ch1);
            paquete2.CanalesIncluidos.Add(ch2);

            repo.Paquetes.Add(paquete1);
            repo.Paquetes.Add(paquete2);

            var cliente = new Cliente { Id = 1, Nombre = "Ana", Apellido = "Gomez", Documento = "12345678", FechaNacimiento = DateTime.Parse("1990-05-12", CultureInfo.InvariantCulture) };
            repo.Clientes.Add(cliente);

            repo.Contratos.Add(new Contrato { Cliente = cliente, Paquete = paquete2 });
            repo.Contratos.Add(new Contrato { Cliente = cliente, Paquete = paquete2 });
            repo.Contratos.Add(new Contrato { Cliente = cliente, Paquete = paquete1 });
        }
    }
}
