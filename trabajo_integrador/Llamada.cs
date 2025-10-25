namespace trabajo_integrador
{
    public class Llamada
    {
        public int Id { get; set; }
        public Cliente ClienteOrigen { get; set; }
        public Cliente ClienteDestino { get; set; }
        public int DuracionMinutos { get; set; }
        public decimal CostoPorMinuto { get; set; }

        public Llamada(int id, Cliente clienteOrigen, Cliente clienteDestino, int duracionMinutos, decimal costoPorMinuto)
        {
            Id = id;
            ClienteOrigen = clienteOrigen;
            ClienteDestino = clienteDestino;
            DuracionMinutos = duracionMinutos;
            CostoPorMinuto = costoPorMinuto;
        }

        public decimal CalcularCostoTotal()
        {
            return DuracionMinutos * CostoPorMinuto;
        }

        public override string ToString()
        {
            return "Llamada #" + Id + " | Origen: " + ClienteOrigen.Nombre + " " + ClienteOrigen.Apellido + " | " +
                   "Destino: " + ClienteDestino.Nombre + " " + ClienteDestino.Apellido + " | " +
                   "Duración: " + DuracionMinutos + " min | Costo total: $" + CalcularCostoTotal().ToString("0.00");

            // return  $"Llamada #{Id} | Origen: {ClienteOrigen.Nombre} {ClienteOrigen.Apellido} | " +
            //         $"Destino: {ClienteDestino.Nombre} {ClienteDestino.Apellido} | " +
            //         $"Duración: {DuracionMinutos} min | Costo total: ${CalcularCostoTotal():0.00}";
        }
    }
}
