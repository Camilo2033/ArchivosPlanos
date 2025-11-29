namespace LibreriaPersonas
{
    public class Persona
    {
        public int ID { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Ciudad { get; set; }
        public string Telefono { get; set; }
        public decimal Saldo { get; set; }

        public Persona() { }

        public Persona(int id, string nombres, string apellidos, string ciudad, string telefono, decimal saldo)
        {
            ID = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Ciudad = ciudad;
            Telefono = telefono;
            Saldo = saldo;
        }
    }
}






