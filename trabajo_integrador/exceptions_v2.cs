using System;
using System.Runtime.Serialization;

namespace trabajo_integrador.Exceptions
{
    // 🔹 PLAN INEXISTENTE
    [Serializable]
    public class PlanInexistenteException : Exception
    {
        public int IdPlan { get; }

        public PlanInexistenteException(int idPlan)
            : base($"El plan seleccionado (Id {idPlan}) no existe.")
        {
            IdPlan = idPlan;
        }

        public PlanInexistenteException() { }
        public PlanInexistenteException(string message) : base(message) { }
        public PlanInexistenteException(string message, Exception inner) : base(message, inner) { }

        protected PlanInexistenteException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            IdPlan = info.GetInt32(nameof(IdPlan));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            info.AddValue(nameof(IdPlan), IdPlan);
            base.GetObjectData(info, context);
        }
    }

    // 🔹 NÚMERO DE LÍNEA EN USO
    [Serializable]
    public class NumeroLineaEnUsoException : Exception
    {
        public int Numero { get; }

        public NumeroLineaEnUsoException(int numero)
            : base($"El número de línea {numero} ya está en uso.")
        {
            Numero = numero;
        }

        public NumeroLineaEnUsoException() { }
        public NumeroLineaEnUsoException(string message) : base(message) { }
        public NumeroLineaEnUsoException(string message, Exception inner) : base(message, inner) { }

        protected NumeroLineaEnUsoException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Numero = info.GetInt32(nameof(Numero));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            info.AddValue(nameof(Numero), Numero);
            base.GetObjectData(info, context);
        }
    }

    // 🔹 LÍNEA NO EXISTE
    [Serializable]
    public class LineaNoExisteException : Exception
    {
        public int Numero { get; }

        public LineaNoExisteException(int numero)
            : base($"La línea {numero} no existe.")
        {
            Numero = numero;
        }

        public LineaNoExisteException()
            : base("La línea especificada no existe.") { }

        public LineaNoExisteException(string message)
            : base(message) { }

        public LineaNoExisteException(string message, Exception inner)
            : base(message, inner) { }

        protected LineaNoExisteException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Numero = info.GetInt32(nameof(Numero));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            info.AddValue(nameof(Numero), Numero);
            base.GetObjectData(info, context);
        }
    }

    // 🔹 LÍNEA SUSPENDIDA
    [Serializable]
    public class LineaSuspendidaException : Exception
    {
        public int Numero { get; }

        public LineaSuspendidaException(int numero)
            : base($"La línea {numero} está suspendida.")
        {
            Numero = numero;
        }

        public LineaSuspendidaException() { }
        public LineaSuspendidaException(string message) : base(message) { }
        public LineaSuspendidaException(string message, Exception inner) : base(message, inner) { }

        protected LineaSuspendidaException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Numero = info.GetInt32(nameof(Numero));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            info.AddValue(nameof(Numero), Numero);
            base.GetObjectData(info, context);
        }
    }

    // 🔹 SALDO INSUFICIENTE
    [Serializable]
    public class SaldoInsuficienteException : Exception
    {
        public decimal Saldo { get; }
        public decimal Requerido { get; }

        public SaldoInsuficienteException(decimal saldo, decimal requerido)
            : base($"Saldo insuficiente. Saldo: ${saldo:0.00}, Requerido: ${requerido:0.00}.")
        {
            Saldo = saldo;
            Requerido = requerido;
        }

        public SaldoInsuficienteException() { }
        public SaldoInsuficienteException(string message) : base(message) { }
        public SaldoInsuficienteException(string message, Exception inner) : base(message, inner) { }

        protected SaldoInsuficienteException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Saldo = info.GetDecimal(nameof(Saldo));
            Requerido = info.GetDecimal(nameof(Requerido));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            info.AddValue(nameof(Saldo), Saldo);
            info.AddValue(nameof(Requerido), Requerido);
            base.GetObjectData(info, context);
        }
    }

    // 🔹 LÍNEAS DE DISTINTO TITULAR
    [Serializable]
    public class LineasDistintoTitularException : Exception
    {
        public LineasDistintoTitularException()
            : base("Las líneas no pertenecen al mismo cliente.") { }

        public LineasDistintoTitularException(string message)
            : base(message) { }

        public LineasDistintoTitularException(string message, Exception inner)
            : base(message, inner) { }

        protected LineasDistintoTitularException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }
    }

    // 🔹 MONTO INVÁLIDO
    [Serializable]
    public class MontoInvalidoException : Exception
    {
        public decimal Monto { get; }

        public MontoInvalidoException(decimal monto)
            : base($"El monto debe ser mayor a 0. Valor recibido: {monto:0.00}.")
        {
            Monto = monto;
        }

        public MontoInvalidoException() { }
        public MontoInvalidoException(string message) : base(message) { }
        public MontoInvalidoException(string message, Exception inner) : base(message, inner) { }

        protected MontoInvalidoException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Monto = info.GetDecimal(nameof(Monto));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            info.AddValue(nameof(Monto), Monto);
            base.GetObjectData(info, context);
        }
    }
}
