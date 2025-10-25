namespace trabajo_integrador
{
    public class Cliente
    {
        // Propiedades básicas
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }

        // Constructor
        public Cliente() { }

        public Cliente(int id, string nombre, string apellido, string dni, string direccion, string telefono)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            Dni = dni;
            Direccion = direccion;
            Telefono = telefono;
        }

        // Método ToString para mostrar información
        public override string ToString()
        {
            // return $"{Nombre} {Apellido} - DNI: {Dni}";
            
            return Nombre + " " + Apellido + " - DNI: " + Dni + " - Tel: " + Telefono;
        }
    }
}
