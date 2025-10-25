using System;
using System.Collections.Generic;
using System.Linq;
using trabajo_integrador.Exceptions;

namespace trabajo_integrador {
    public class EmpresaTelefonia {
        private readonly List<Cliente> clientes = new List<Cliente>();
        private readonly List<Plan> planes = new List<Plan>();
        private readonly List<Linea> lineas = new List<Linea>();

        public EmpresaTelefonia() {
            planes.Add(new Plan(1, "Prepago", 0, 0.10m, 0.02m));
            planes.Add(new Plan(2, "Pospago", 1500, 0.05m, 0.01m));
        }

        public Cliente BuscarCliente(string dni) => clientes.FirstOrDefault(c => c.Dni == dni);
        public Linea BuscarLinea(int numero) => lineas.FirstOrDefault(l => l.Numero == numero);
        public bool Plan_existe(int idPlan) => planes.Any(p => p.Id == idPlan);
        public List<Linea> ObtenerLineas() => lineas;

        public void AgregarLinea(string dni, string nombre, string apellido, string direccion, string telefono, int idPlan, int numeroLinea) {
            var plan = planes.FirstOrDefault(p => p.Id == idPlan);
            if(plan == null) throw new PlanInexistenteException(idPlan);

            var cliente = BuscarCliente(dni);
            if(cliente == null) {
                cliente = new Cliente(clientes.Count + 1, nombre, apellido, dni, direccion, telefono);
                clientes.Add(cliente);
            }

            if(lineas.Any(l => l.Numero == numeroLinea))
                throw new NumeroLineaEnUsoException(numeroLinea);

            var nuevaLinea = new Linea(numeroLinea, cliente, plan);
            nuevaLinea.Recargar(100); // saldo inicial
            lineas.Add(nuevaLinea);
        }

        public void EliminarLinea(int numeroLinea) {
            var linea = BuscarLinea(numeroLinea) ?? throw new LineaNoExisteException(numeroLinea);
            lineas.Remove(linea);

            var cliente = linea.Titular;
            if(!lineas.Any(l => l.Titular.Dni == cliente.Dni))
                clientes.Remove(cliente);
        }

        public void RealizarLlamada(int numeroLinea) {
            var linea = BuscarLinea(numeroLinea) ?? throw new LineaNoExisteException(numeroLinea);
            if(!linea.Activa) throw new LineaSuspendidaException(numeroLinea);
            const decimal costo = 10m;
            if(linea.Saldo < costo) throw new SaldoInsuficienteException(linea.Saldo, costo);
            linea.Saldo -= costo;
        }

        public void EnviarMensaje(int numeroLinea) {
            var linea = BuscarLinea(numeroLinea) ?? throw new LineaNoExisteException(numeroLinea);
            if(!linea.Activa) throw new LineaSuspendidaException(numeroLinea);
            const decimal costo = 2m;
            if(linea.Saldo < costo) throw new SaldoInsuficienteException(linea.Saldo, costo);
            linea.Saldo -= costo;
        }

        public void RecargarSaldo(int numeroLinea, decimal monto) {
            var linea = BuscarLinea(numeroLinea) ?? throw new LineaNoExisteException(numeroLinea);
            if(monto <= 0) throw new MontoInvalidoException(monto);
            linea.Recargar(monto);
        }

        // Devuelvo el nuevo estado por comodidad (true=activa, false=suspendida)
        public bool CambiarEstadoLinea(int numeroLinea) {
            var linea = BuscarLinea(numeroLinea) ?? throw new LineaNoExisteException(numeroLinea);
            linea.Activa = !linea.Activa;
            return linea.Activa;
        }

        public void TransferirSaldo(int numeroOrigen, int numeroDestino, decimal monto) {
            var origen = BuscarLinea(numeroOrigen) ?? throw new LineaNoExisteException(numeroOrigen);
            var destino = BuscarLinea(numeroDestino) ?? throw new LineaNoExisteException(numeroDestino);

            if(origen.Titular.Dni != destino.Titular.Dni)
                throw new LineasDistintoTitularException();

            if(monto <= 0) throw new MontoInvalidoException(monto);
            if(origen.Saldo < monto) throw new SaldoInsuficienteException(origen.Saldo, monto);

            origen.Saldo -= monto;
            destino.Saldo += monto;
        }

        // Listar todas las líneas de un cliente
        public void ListarLineasDeCliente(string dni) {
          var cliente = BuscarCliente(dni);
          if(cliente == null) {
            Console.WriteLine("El cliente no existe.");
            return;
          }

          var lineasCliente = lineas.Where(l => l.Titular.Dni == dni).ToList();
          Console.WriteLine("Líneas del cliente " + cliente.Nombre + " " + cliente.Apellido + ":");

          foreach(var l in lineasCliente) {
            string estado = l.Activa ? "Activa" : "Suspendida";
            Console.WriteLine(" - N° " + l.Numero + " | Plan: " + l.PlanActual.Nombre + " | Saldo: $" + l.Saldo + " | Estado: " + estado);
          }
        }

        // Listar todos los clientes con sus líneas
        public void ListarClientesYLineas() {
          if(!clientes.Any()) {
            Console.WriteLine("No hay clientes registrados.");
            return;
          }

          foreach(var cliente in clientes) {
            Console.WriteLine("Cliente: " + cliente.Nombre + " " + cliente.Apellido + " (DNI: " + cliente.Dni + ")");

            var lineasCliente = lineas.Where(l => l.Titular.Dni == cliente.Dni).ToList();

            if(lineasCliente.Any()) {
              foreach(var l in lineasCliente) {
                string estado = l.Activa ? "Activa" : "Suspendida";
                Console.WriteLine("   - Línea: " + l.Numero + " | Plan: " + l.PlanActual.Nombre + " | Saldo: $" + l.Saldo + " | Estado: " + estado);
              }
            }else {
              Console.WriteLine("   (Sin líneas registradas)");
            }
          }
        }
        public void MostrarPlanes() {
          Console.WriteLine("Planes disponibles:");
          foreach(var p in planes) {
            Console.WriteLine(p.Id + " - " + p);
            // Console.WriteLine(p.Id + " - " + p.Nombre + " | Costo: $" + p.Costo + " | Duración: " + p.Duracion + " min");
          }
        }
        public void PrecargarDatos() { Random rnd = new Random();


            // 🔹 Listas de nombres y apellidos reales
            string[] nombres = { "Juan", "María", "Carlos", "Lucía", "Sofía", "Andrés", "Valentina", "Martín", "Paula", "Federico" };
            string[] apellidos = { "Pérez", "Gómez", "Rodríguez", "Fernández", "López", "Martínez", "Sánchez", "Romero", "Torres", "Álvarez" };
            string[] calles = { "Belgrano", "Rivadavia", "San Martín", "Mitre", "Lavalle", "Urquiza", "Sarmiento", "9 de Julio", "Alem" };

            for(int i = 0; i < 8; i++) // 8 clientes
            {
                string nombre = nombres[rnd.Next(nombres.Length)];
                string apellido = apellidos[rnd.Next(apellidos.Length)];
                string calle = calles[rnd.Next(calles.Length)];
                int numeroCalle = rnd.Next(100, 9999);

                var cliente = new Cliente {
                Dni = rnd.Next(10000000, 50000000).ToString(),
                Nombre = nombre,
                Apellido = apellido,
                Direccion = calle + " " + numeroCalle,
                Telefono = "11-" + rnd.Next(4000, 5999) + "-" + rnd.Next(1000, 9999)
                };
                clientes.Add(cliente);

                int cantidadLineas = rnd.Next(3, 5); // entre 3 y 4 líneas
                int lineaActivaIndex = rnd.Next(cantidadLineas); // al menos una activa

                for(int j = 0; j < cantidadLineas; j++) {
                var linea = new Linea {
                    Numero = rnd.Next(1500000, 1599999),
                    Titular = cliente,
                    PlanActual = planes[rnd.Next(planes.Count)],
                    Saldo = 100, // saldo fijo
                    Activa = (j == lineaActivaIndex) || rnd.Next(0, 2) == 1 // forzamos al menos una activa
                };
                lineas.Add(linea);
                }
            }

          Console.WriteLine("✅ Precarga exitosa: " + clientes.Count + " clientes, " + lineas.Count + " líneas.");
        }
    }
}
