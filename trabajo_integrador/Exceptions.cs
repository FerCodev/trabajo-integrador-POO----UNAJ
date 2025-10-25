using System;

namespace trabajo_integrador {
    public class PlanInexistenteException: Exception {
        public int IdPlan { get; }
        public PlanInexistenteException(int idPlan)
            : base($"El plan seleccionado (Id {idPlan}) no existe.") => IdPlan = idPlan;
    }

    public class NumeroLineaEnUsoException: Exception {
        public int Numero { get; }
        public NumeroLineaEnUsoException(int numero)
            : base($"El número de línea {numero} ya está en uso.") => Numero = numero;
    }

    public class LineaNoExisteException: Exception {
        public int Numero { get; }
        public LineaNoExisteException(int numero)
            : base($"La línea {numero} no existe.") => Numero = numero;
    }

    public class LineaSuspendidaException: Exception {
        public int Numero { get; }
        public LineaSuspendidaException(int numero)
            : base($"La línea {numero} está suspendida.") => Numero = numero;
    }

    public class SaldoInsuficienteException: Exception {
        public decimal Saldo { get; }
        public decimal Requerido { get; }
        public SaldoInsuficienteException(decimal saldo, decimal requerido)
            : base($"Saldo insuficiente. Saldo: ${saldo:0.00}, Requerido: ${requerido:0.00}.") {
            Saldo = saldo; Requerido = requerido;
        }
    }

    public class LineasDistintoTitularException: Exception {
        public LineasDistintoTitularException()
            : base("Las líneas no pertenecen al mismo cliente.") { }
    }

    public class MontoInvalidoException: Exception {
        public decimal Monto { get; }
        public MontoInvalidoException(decimal monto)
            : base($"El monto debe ser mayor a 0. Valor recibido: {monto}.") => Monto = monto;
    }
}
