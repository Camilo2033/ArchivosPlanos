namespace LibreriaPersonas
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public string Contrasena { get; set; }
        public bool Activo { get; set; }

        public Usuario() { }

        public Usuario(string nombre, string contrasena, bool activo)
        {
            Nombre = nombre;
            Contrasena = contrasena;
            Activo = activo;
        }
    }
}



