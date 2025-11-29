using System;
using System.Linq;
using LibreriaPersonas;
using System.Collections.Generic;

namespace AppPersonas
{
    class Program
    {
        static string usuarioActual = "";

        static void Main(string[] args)
        {
            AdministradorArchivos.InicializarArchivos();

            Console.WriteLine("=== TALLER 6 - ARCHIVOS PLANOS ===\n");

            if (!Login())
            {
                Console.WriteLine("No fue posible iniciar sesión. Saliendo...");
                return;
            }

            Menu();
        }

        // ============================
        // LOGIN
        // ============================
        static bool Login()
        {
            var usuarios = AdministradorArchivos.LeerUsuarios();
            int intentos = 0;
            Usuario ultimo = null;

            while (intentos < 3)
            {
                Console.Write("Usuario: ");
                string u = Console.ReadLine();

                Console.Write("Contraseña: ");
                string p = Console.ReadLine();

                ultimo = usuarios.FirstOrDefault(x => x.Nombre == u);

                if (ultimo != null)
                {
                    if (!ultimo.Activo)
                    {
                        Console.WriteLine("Usuario bloqueado.");
                        return false;
                    }

                    if (ultimo.Contrasena == p)
                    {
                        usuarioActual = u;
                        AdministradorArchivos.Log(u, "Inicio de sesión exitoso");
                        return true;
                    }
                }

                intentos++;
                Console.WriteLine($"Credenciales incorrectas ({intentos}/3)");
            }

            if (ultimo != null)
            {
                ultimo.Activo = false;
                AdministradorArchivos.GuardarUsuarios(usuarios);
                AdministradorArchivos.Log(ultimo.Nombre, "Usuario bloqueado por intentos fallidos");
            }

            return false;
        }

        // ============================
        // MENÚ PRINCIPAL
        // ============================
        static void Menu()
        {
            int op = 0;

            do
            {
                Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
                Console.WriteLine("1. Crear persona");
                Console.WriteLine("2. Editar persona");
                Console.WriteLine("3. Eliminar persona");
                Console.WriteLine("4. Listar personas");
                Console.WriteLine("5. Informe por ciudad");
                Console.WriteLine("6. Exportar informe a Excel");
                Console.WriteLine("7. Salir");

                Console.Write("Seleccione una opción: ");
                int.TryParse(Console.ReadLine(), out op);

                switch (op)
                {
                    case 1: CrearPersona(); break;
                    case 2: EditarPersona(); break;
                    case 3: EliminarPersona(); break;
                    case 4: ListarPersonas(); break;
                    case 5: InformePorCiudad(); break;
                    case 6: ExportarExcel(); break;
                }

            } while (op != 7);
        }

        // ============================
        // CREAR PERSONA
        // ============================
        static void CrearPersona()
        {
            var personas = AdministradorArchivos.LeerPersonas();

            Console.WriteLine("\n--- CREAR PERSONA ---");

            int id;
            while (true)
            {
                Console.Write("ID: ");
                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine("❌ Debe ser un número.");
                    continue;
                }
                if (personas.Any(p => p.ID == id))
                {
                    Console.WriteLine("❌ El ID ya existe.");
                    continue;
                }
                break;
            }

            string nombres;
            while (true)
            {
                Console.Write("Nombres: ");
                nombres = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nombres))
                {
                    Console.WriteLine("❌ Los nombres no pueden estar vacíos.");
                    continue;
                }
                break;
            }

            string apellidos;
            while (true)
            {
                Console.Write("Apellidos: ");
                apellidos = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(apellidos))
                {
                    Console.WriteLine("❌ Los apellidos no pueden estar vacíos.");
                    continue;
                }
                break;
            }

            string ciudad;
            while (true)
            {
                Console.Write("Ciudad: ");
                ciudad = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(ciudad))
                {
                    Console.WriteLine("❌ La ciudad no puede estar vacía.");
                    continue;
                }
                break;
            }

            string telefono;
            while (true)
            {
                Console.Write("Teléfono: ");
                telefono = Console.ReadLine();

                if (!telefono.All(char.IsDigit) || telefono.Length < 7 || telefono.Length > 10)
                {
                    Console.WriteLine("❌ Teléfono inválido.");
                    continue;
                }
                break;
            }

            decimal saldo;
            while (true)
            {
                Console.Write("Saldo: ");
                if (!decimal.TryParse(Console.ReadLine(), out saldo) || saldo < 0)
                {
                    Console.WriteLine("❌ Saldo inválido.");
                    continue;
                }
                break;
            }

            personas.Add(new Persona(id, nombres, apellidos, ciudad, telefono, saldo));
            AdministradorArchivos.GuardarPersonas(personas);
            AdministradorArchivos.Log(usuarioActual, $"Creó persona {id}");

            Console.WriteLine("✅ Persona creada.");
        }

        // ============================
        // EDITAR PERSONA
        // ============================
        static void EditarPersona()
        {
            var personas = AdministradorArchivos.LeerPersonas();

            Console.Write("\nID a editar: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("❌ Debe ser número.");
                return;
            }

            var p = personas.FirstOrDefault(x => x.ID == id);

            if (p == null)
            {
                Console.WriteLine("❌ No existe.");
                return;
            }

            Console.WriteLine("Presione ENTER para mantener valor actual.");

            Console.Write($"Nombres ({p.Nombres}): ");
            string nuevoNom = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuevoNom))
                p.Nombres = nuevoNom;

            Console.Write($"Apellidos ({p.Apellidos}): ");
            string nuevoApe = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuevoApe))
                p.Apellidos = nuevoApe;

            Console.Write($"Ciudad ({p.Ciudad}): ");
            string nuevaCiudad = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuevaCiudad))
                p.Ciudad = nuevaCiudad;

            Console.Write($"Teléfono ({p.Telefono}): ");
            string nuevoTel = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nuevoTel))
            {
                if (nuevoTel.All(char.IsDigit) && nuevoTel.Length >= 7 && nuevoTel.Length <= 10)
                    p.Telefono = nuevoTel;
                else
                    Console.WriteLine("❌ Teléfono inválido. Se mantiene el anterior.");
            }

            Console.Write($"Saldo ({p.Saldo}): ");
            string textSaldo = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(textSaldo))
            {
                decimal nuevoSaldo;
                if (decimal.TryParse(textSaldo, out nuevoSaldo) && nuevoSaldo >= 0)
                    p.Saldo = nuevoSaldo;
                else
                    Console.WriteLine("❌ Saldo inválido.");
            }

            AdministradorArchivos.GuardarPersonas(personas);
            AdministradorArchivos.Log(usuarioActual, $"Editó persona {id}");

            Console.WriteLine("✅ Persona editada.");
        }

        // ============================
        // ELIMINAR PERSONA
        // ============================
        static void EliminarPersona()
        {
            var personas = AdministradorArchivos.LeerPersonas();

            Console.Write("\nID a eliminar: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("❌ Debe ser número.");
                return;
            }

            var p = personas.FirstOrDefault(x => x.ID == id);

            if (p == null)
            {
                Console.WriteLine("❌ No existe.");
                return;
            }

            Console.WriteLine($"\nID: {p.ID}\nNombre: {p.Nombres} {p.Apellidos}\nCiudad: {p.Ciudad}\nTel: {p.Telefono}\nSaldo: {p.Saldo}");
            Console.Write("\n¿Eliminar? (s/n): ");

            if (Console.ReadLine().ToLower() == "s")
            {
                personas.Remove(p);
                AdministradorArchivos.GuardarPersonas(personas);
                AdministradorArchivos.Log(usuarioActual, $"Eliminó persona {id}");

                Console.WriteLine("✅ Eliminada.");
            }
            else
            {
                Console.WriteLine("Cancelado.");
            }
        }

        // ============================
        // LISTAR
        // ============================
        static void ListarPersonas()
        {
            var personas = AdministradorArchivos.LeerPersonas();

            Console.WriteLine("\n--- LISTA DE PERSONAS ---\n");

            foreach (var p in personas)
            {
                Console.WriteLine($"{p.ID} - {p.Nombres} {p.Apellidos} - Ciudad: {p.Ciudad} - Tel: {p.Telefono} - Saldo: {p.Saldo:N2}");
            }
        }

        // ============================
        // INFORME POR CIUDAD (FORMATO EXACTO)
        // ============================
        static void InformePorCiudad()
        {
            var personas = AdministradorArchivos.LeerPersonas();

            Console.WriteLine("\n=== INFORME POR CIUDAD ===\n");

            var grupos = personas
                .GroupBy(p => p.Ciudad)
                .OrderBy(g => g.Key);

            decimal totalGeneral = 0;

            foreach (var grupo in grupos)
            {
                Console.WriteLine($"Ciudad: {grupo.Key}\n");

                Console.WriteLine("ID\tNombres\t\tApellidos\tSaldo");
                Console.WriteLine("—\t—-------------\t—------------\t—----------");

                decimal subtotal = 0;

                foreach (var p in grupo)
                {
                    Console.WriteLine($"{p.ID}\t{p.Nombres}\t\t{p.Apellidos}\t\t{p.Saldo:N2}");
                    subtotal += p.Saldo;
                }

                Console.WriteLine("\t\t\t\t=======");
                Console.WriteLine($"Total: {grupo.Key}\t\t\t{subtotal:N2}\n");

                totalGeneral += subtotal;
            }

            Console.WriteLine("\t\t\t\t=======");
            Console.WriteLine($"Total General:\t\t\t{totalGeneral:N2}\n");
        }

        // ============================
        // EXPORTAR A EXCEL
        // ============================
        static void ExportarExcel()
        {
            var personas = AdministradorArchivos.LeerPersonas();
            string ruta = AdministradorArchivos.ExportarExcel(personas);

            Console.WriteLine($"\n📁 Informe exportado a Excel:\n{ruta}\n");
        }
    }
}


