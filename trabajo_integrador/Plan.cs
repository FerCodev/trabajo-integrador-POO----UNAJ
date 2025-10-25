namespace trabajo_integrador
{
    public class Plan
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Costo { get; set; }
        public decimal CostoLlamada { get; set; }
        public decimal CostoMensaje { get; set; }
        public int Duracion { get; set; }

        public Plan() { }

        public Plan(int id, string nombre, decimal costo, decimal costoLlamada, decimal costoMensaje)
        {
            Id = id;
            Nombre = nombre;
            Costo = costo;
            CostoLlamada = costoLlamada;
            CostoMensaje = costoMensaje;
        }

        public override string ToString()
        {
            return Nombre + " | Costo: $" + Costo + " | Duración: " + Duracion + " min";
        }
    }
}

