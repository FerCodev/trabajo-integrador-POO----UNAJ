namespace trabajo_integrador
{
    public class Linea //epresenta una línea telefónica (objeto del dominio: lo que la empresa administra).
    {
        public int Numero { get; set; } //el número de la línea (identificador público y simple).
        public Cliente Titular { get; set; } //relación “tiene un” con Cliente (composición/agregación: una línea pertenece a un cliente).
        public Plan PlanActual { get; set; } //otra relación “tiene un” con Plan (la línea está asociada a un plan).
        public decimal Saldo { get; set; } //dinero disponible; decimal es ideal para dinero.
        public bool Activa { get; set; } //indica si está operativa (true) o suspendida (false).

        public Linea() { } //útil para serialización, precargas o instanciación gradual.

        public Linea(int numero, Cliente titular, Plan planActual) //Constructor principal
        {
            Numero = numero;
            Titular = titular;
            PlanActual = planActual;
            Saldo = 0;
            Activa = true;
        }

        public void Recargar(decimal monto) //suma al saldo (no valida monto ≤ 0; esa validación la hace la empresa antes de llamar)
        {
            Saldo += monto;
        }

        public void Suspender()
        {
            Activa = false;
        }

        public void Reactivar()
        {
            Activa = true;
        }

        public override string ToString()
        {
            string estado = Activa ? "Activa" : "Suspendida";
            // return $"Línea {Numero} ({estado}) - Cliente: {Titular.Nombre} {Titular.Apellido} - Plan: {PlanActual.Nombre}";
            return "Línea " + Numero + " (" + estado + ") - Cliente: " + Titular.Nombre + " " + Titular.Apellido + " - Plan: " + PlanActual.Nombre;
        }
    }
}

