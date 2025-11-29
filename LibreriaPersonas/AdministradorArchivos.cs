using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LibreriaPersonas
{
    public static class AdministradorArchivos
    {
        private static string RutaBase => Directory.GetCurrentDirectory();
        private static string RutaUsuarios => Path.Combine(RutaBase, "Users.txt");
        private static string RutaPersonas => Path.Combine(RutaBase, "Personas.txt");
        private static string RutaLog => Path.Combine(RutaBase, "log.txt");
        private static string RutaExcel => Path.Combine(RutaBase, "Informe.xlsx");

        public static void InicializarArchivos()
        {
            if (!File.Exists(RutaUsuarios))
            {
                List<string> lineas = new();
                for (int i = 1; i <= 15; i++)
                    lineas.Add($"user{i},pass{i},true");

                File.WriteAllLines(RutaUsuarios, lineas);
            }

            if (!File.Exists(RutaPersonas))
                File.WriteAllText(RutaPersonas, "");

            if (!File.Exists(RutaLog))
                File.WriteAllText(RutaLog, "");
        }

        public static List<Usuario> LeerUsuarios()
        {
            InicializarArchivos();
            return File.ReadAllLines(RutaUsuarios)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l =>
                {
                    var d = l.Split(',');
                    return new Usuario(d[0], d[1], bool.Parse(d[2]));
                }).ToList();
        }

        public static void GuardarUsuarios(List<Usuario> usuarios)
        {
            var lineas = usuarios.Select(u => $"{u.Nombre},{u.Contrasena},{u.Activo}");
            File.WriteAllLines(RutaUsuarios, lineas);
        }

        public static List<Persona> LeerPersonas()
        {
            InicializarArchivos();

            return File.ReadAllLines(RutaPersonas)
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => l.Split(','))
    .Where(d => d.Length == 6)   // <── filtro
    .Select(d => new Persona(
        int.Parse(d[0]),
        d[1],
        d[2],
        d[3],
        d[4],
        decimal.Parse(d[5])
    ))
    .ToList();

        }

        public static void GuardarPersonas(List<Persona> personas)
        {
            var lineas = personas.Select(p =>
                $"{p.ID},{p.Nombres},{p.Apellidos},{p.Ciudad},{p.Telefono},{p.Saldo}");
            File.WriteAllLines(RutaPersonas, lineas);
        }

        public static void Log(string usuario, string mensaje)
        {
            string linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {usuario} | {mensaje}";
            File.AppendAllLines(RutaLog, new[] { linea });
        }

        // ============================
        // EXPORTAR A EXCEL
        // ============================
        public static string ExportarExcel(List<Persona> personas)
        {
            using (var fs = new FileStream(RutaExcel, FileMode.Create, FileAccess.Write))
            using (var writer = new StreamWriter(fs))
            {
                writer.WriteLine("Ciudad,ID,Nombres,Apellidos,Telefono,Saldo");

                foreach (var p in personas)
                {
                    writer.WriteLine($"{p.Ciudad},{p.ID},{p.Nombres},{p.Apellidos},{p.Telefono},{p.Saldo}");
                }
            }

            return RutaExcel;
        }
    }
}

