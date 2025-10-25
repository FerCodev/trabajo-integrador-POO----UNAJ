using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using trabajo_integrador;
using trabajo_integrador.Exceptions;

namespace trabajo_integrador {
    class Empresa {
        static EmpresaTelefonia empresa = new EmpresaTelefonia();

        static void Main(string[] args) {
            bool salir = false;
            while(!salir) {
                MostrarMenu();
                Console.Write("Ingrese una opción: ");
                string opcion = Console.ReadLine();
                Console.Clear();

                switch(opcion) {
                    case "1": OpcionAgregarLinea(); break;
                    case "2": OpcionEliminarLinea(); break;
                    case "3": OpcionRealizarLlamada(); break;
                    case "4": OpcionEnviarMensaje(); break;
                    case "5": OpcionRecargar(); break;
                    case "6": OpcionSuspenderReactivar(); break;
                    case "7": OpcionTransferirSaldo(); break;
                    case "8": OpcionListarLineasCliente(); break;
                    case "9": OpcionListarClientesYLineas(); break;
                    case "10": OpcionMostrarPlanes(); break;
                    case "11": generar_pdf(empresa); break;
                    case "99": OpcionPrecargarDatos(); break;
                    case "0": salir = true; break;
                    default: PrintWarn("Opción inválida."); EsperarParaVolver(); break;
                }
            }
            Console.WriteLine("Saliendo... Hasta luego.");
        }

        static void MostrarMenu() {
            Console.WriteLine("=== Menú - Compañía de Telefonía Móvil ===");
            Console.WriteLine("0 - Salir");
            Console.WriteLine("1 - Agregar nueva línea a cliente");
            Console.WriteLine("2 - Eliminar línea de un cliente");
            Console.WriteLine("3 - Realizar una llamada desde una línea");
            Console.WriteLine("4 - Enviar un mensaje desde una línea");
            Console.WriteLine("5 - Recargar saldo en una línea");
            Console.WriteLine("6 - Suspender o reactivar una línea");
            Console.WriteLine("7 - Transferir saldo entre dos líneas del mismo cliente");
            Console.WriteLine("8 - Listar todas las líneas de un cliente");
            Console.WriteLine("9 - Listar todos los clientes con sus líneas");
            Console.WriteLine("10 - Mostrar planes disponibles");
            Console.WriteLine("11 - Generar PDF");
            Console.WriteLine();
        }

        // ===== Opción 1: Agregar línea =====
        static void OpcionAgregarLinea() {
            Console.WriteLine("Agregar nueva línea");

            // --- DNI + cliente existente ---
            string dni;
            do {
                Console.Write("DNI del cliente: ");
                dni = (Console.ReadLine() ?? "").Trim();
                if(!EsDniValido(dni)) PrintError("DNI inválido. Debe tener 7 u 8 dígitos numéricos.");
            } while(!EsDniValido(dni));

            var clienteExistente = empresa.BuscarCliente(dni);

            string nombre, apellido, direccion, telefono;
            if(clienteExistente != null) {
                PrintWarn($"El DNI ya está registrado para: {clienteExistente.Nombre} {clienteExistente.Apellido}");
                Console.Write("¿Desea agregar una nueva línea a este cliente? (S/N): ");
                var resp = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
                if(resp != "S") { PrintWarn("Operación cancelada."); EsperarParaVolver(); return; }

                nombre = clienteExistente.Nombre;
                apellido = clienteExistente.Apellido;
                direccion = clienteExistente.Direccion;
                telefono = clienteExistente.Telefono;
            }
            else {
                do {
                    Console.Write("Nombre: "); nombre = (Console.ReadLine() ?? "").Trim();
                    if(!EsSoloTexto(nombre)) PrintError("El nombre sólo puede contener letras y espacios.");
                } while(!EsSoloTexto(nombre));

                do {
                    Console.Write("Apellido: "); apellido = (Console.ReadLine() ?? "").Trim();
                    if(!EsSoloTexto(apellido)) PrintError("El apellido sólo puede contener letras y espacios.");
                } while(!EsSoloTexto(apellido));

                Console.Write("Dirección: "); direccion = (Console.ReadLine() ?? "").Trim();

                do {
                    Console.Write("Teléfono de contacto: "); telefono = (Console.ReadLine() ?? "").Trim();
                    if(!EsTelefonoValido(telefono)) PrintError("Teléfono inválido. 7 a 15 dígitos.");
                } while(!EsTelefonoValido(telefono));
            }

            // --- Plan ---
            empresa.MostrarPlanes();
            int idPlan;
            while(true) {
                Console.Write("Id del plan a contratar: ");
                if(int.TryParse(Console.ReadLine(), out idPlan) && empresa.Plan_existe(idPlan)) break;
                PrintError("Plan inválido. Intente nuevamente.");
            }

            // --- Número de línea ---
            int numeroLinea;
            while(true) {
                Console.Write("Número de línea (entero): ");
                if(int.TryParse(Console.ReadLine(), out numeroLinea) && numeroLinea > 0) break;
                PrintError("Número de línea inválido.");
            }

            // --- Llamada al servicio con try/catch específicos ---
            try {
                empresa.AgregarLinea(dni, nombre, apellido, direccion, telefono, idPlan, numeroLinea);
                PrintOk("Línea agregada correctamente.");
            }
            catch(PlanInexistenteException ex) { PrintError(ex.Message); }
            catch(NumeroLineaEnUsoException ex) { PrintError(ex.Message); }
            EsperarParaVolver();
        }

        // ===== Opción 2: Eliminar línea =====
        static void OpcionEliminarLinea() {
            if(!LeerEntero("Número de línea a eliminar: ", out int numeroLinea)) return;
            try {
                empresa.EliminarLinea(numeroLinea);
                PrintOk("Línea eliminada correctamente.");
            }
            catch(LineaNoExisteException ex) { PrintError(ex.Message); }
            EsperarParaVolver();
        }

        // ===== Opción 3: Llamada =====
        static void OpcionRealizarLlamada() {
            if(!LeerEntero("Número de línea desde la que llamar: ", out int numeroLinea)) return;
            try {
                empresa.RealizarLlamada(numeroLinea);
                var l = empresa.BuscarLinea(numeroLinea);
                PrintOk($"Llamada realizada. Saldo restante: ${l.Saldo:0.00}");
            }
            catch(LineaNoExisteException ex) { PrintError(ex.Message); }
            catch(LineaSuspendidaException ex) { PrintError(ex.Message); }
            catch(SaldoInsuficienteException ex) { PrintError(ex.Message); }
            EsperarParaVolver();
        }

        // ===== Opción 4: Mensaje =====
        static void OpcionEnviarMensaje() {
            if(!LeerEntero("Número de línea desde la que enviar mensaje: ", out int numeroLinea)) return;
            try {
                empresa.EnviarMensaje(numeroLinea);
                var l = empresa.BuscarLinea(numeroLinea);
                PrintOk($"Mensaje enviado. Saldo restante: ${l.Saldo:0.00}");
            }
            catch(LineaNoExisteException ex) { PrintError(ex.Message); }
            catch(LineaSuspendidaException ex) { PrintError(ex.Message); }
            catch(SaldoInsuficienteException ex) { PrintError(ex.Message); }
            EsperarParaVolver();
        }

        // ===== Opción 5: Recargar =====
        static void OpcionRecargar() {
            if(!LeerEntero("Número de línea a recargar: ", out int numeroLinea)) return;
            Console.Write("Monto a recargar: ");
            if(!decimal.TryParse(Console.ReadLine(), out decimal monto) || monto <= 0) {
                PrintError("Monto inválido."); EsperarParaVolver(); return;
            }
            try {
                empresa.RecargarSaldo(numeroLinea, monto);
                var l = empresa.BuscarLinea(numeroLinea);
                PrintOk($"Saldo recargado. Nuevo saldo: ${l.Saldo:0.00}");
            }
            catch(LineaNoExisteException ex) { PrintError(ex.Message); }
            catch(MontoInvalidoException ex) { PrintError(ex.Message); }
            EsperarParaVolver();
        }

        // ===== Opción 6: Suspender/Reactivar =====
        static void OpcionSuspenderReactivar() {
            if(!LeerEntero("Número de línea: ", out int numeroLinea)) return;
            try {
                bool activa = empresa.CambiarEstadoLinea(numeroLinea);
                PrintOk($"Línea {(activa ? "activada" : "suspendida")} correctamente.");
            }
            catch(LineaNoExisteException ex) { PrintError(ex.Message); }
            EsperarParaVolver();
        }

        // ===== Opción 7: Transferir saldo =====
        static void OpcionTransferirSaldo() {
            if(!LeerEntero("Número de línea origen: ", out int origen)) return;
            if(!LeerEntero("Número de línea destino: ", out int destino)) return;
            Console.Write("Monto a transferir: ");
            if(!decimal.TryParse(Console.ReadLine(), out decimal monto)) { PrintError("Monto inválido."); EsperarParaVolver(); return; }

            try {
                empresa.TransferirSaldo(origen, destino, monto);
                PrintOk("Transferencia realizada correctamente.");
            }
            catch(LineaNoExisteException ex) { PrintError(ex.Message); }
            catch(LineasDistintoTitularException ex) { PrintError(ex.Message); }
            catch(MontoInvalidoException ex) { PrintError(ex.Message); }
            catch(SaldoInsuficienteException ex) { PrintError(ex.Message); }
            EsperarParaVolver();
        }

        // ===== Opción 8/9/10: Listados =====
        static void OpcionListarLineasCliente() {
            Console.Write("DNI del cliente: ");
            var dni = (Console.ReadLine() ?? "").Trim();
            if(!EsDniValido(dni)) { PrintError("DNI inválido."); EsperarParaVolver(); return; }
            empresa.ListarLineasDeCliente(dni);
            EsperarParaVolver();
        }
        static void OpcionListarClientesYLineas() { empresa.ListarClientesYLineas(); EsperarParaVolver(); }
        static void OpcionMostrarPlanes() { empresa.MostrarPlanes(); EsperarParaVolver(); }

        // ===== Precarga y PDF =====
        static void OpcionPrecargarDatos() {
            empresa.PrecargarDatos();
            PrintOk("Datos de prueba precargados.");
            EsperarParaVolver();
        }

        static void generar_pdf(EmpresaTelefonia empresa) {
            try {
                string ruta = @"..\..\archivos\pdfs\lineas_exportadas.pdf";
                Document doc = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20);
                PdfWriter.GetInstance(doc, new FileStream(ruta, FileMode.Create));
                doc.Open();

                var titulo = new Paragraph("Listado de Líneas Telefónicas") {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20f,
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
                };
                doc.Add(titulo);

                PdfPTable tabla = new PdfPTable(6) { WidthPercentage = 100 };
                tabla.SetWidths(new float[] { 20f, 35f, 20f, 15f, 10f, 15f });

                string[] encabezados = { "Número de Línea", "Nombre titular", "DNI", "Plan", "Saldo", "Activa" };
                foreach(var enc in encabezados) {
                    var celda = new PdfPCell(new Phrase(enc, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10))) { BackgroundColor = BaseColor.LIGHT_GRAY, HorizontalAlignment = Element.ALIGN_CENTER };
                    tabla.AddCell(celda);
                }

                foreach(var linea in empresa.ObtenerLineas()) {
                    string nombreCompleto = linea.Titular.Nombre + " " + linea.Titular.Apellido;
                    tabla.AddCell(linea.Numero.ToString());
                    tabla.AddCell(nombreCompleto);
                    tabla.AddCell(linea.Titular.Dni);
                    tabla.AddCell(linea.PlanActual.Nombre);
                    tabla.AddCell("$" + linea.Saldo.ToString("0.00"));
                    tabla.AddCell(linea.Activa ? "Sí" : "No");
                }

                doc.Add(tabla);
                doc.Close();

                PrintOk($"PDF generado correctamente en: {Path.GetFullPath(ruta)}");
            }
            catch(Exception ex) {
                PrintError("Error al generar el PDF: " + ex.Message);
            }
            EsperarParaVolver();
        }

        // ===== Helpers de UI (sin ConsolaHelper) =====
        static void PrintOk(string msg) => Print(msg, ConsoleColor.Green);
        static void PrintWarn(string msg) => Print(msg, ConsoleColor.Yellow);
        static void PrintError(string msg) => Print(msg, ConsoleColor.Red);
        static void Print(string msg, ConsoleColor color) {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ForegroundColor = prev;
        }

        static bool LeerEntero(string prompt, out int value) {
            Console.Write(prompt);
            if(!int.TryParse(Console.ReadLine(), out value)) {
                PrintError("Número inválido."); EsperarParaVolver(); return false;
            }
            return true;
        }

        static void EsperarParaVolver() {
            Console.WriteLine();
            Console.WriteLine("Presione cualquier tecla para volver al menú principal...");
            Console.ReadKey();
            Console.Clear();
        }

        // ===== Validaciones (sin dependencia de UI) =====
        static bool EsDniValido(string dni) {
            if(string.IsNullOrEmpty(dni)) return false;
            if(dni.Length < 7 || dni.Length > 8) return false;
            foreach(char c in dni) if(!char.IsDigit(c)) return false;
            return true;
        }

        static bool EsSoloTexto(string texto) {
            if(string.IsNullOrWhiteSpace(texto)) return false;
            foreach(char c in texto) if(!char.IsLetter(c) && c != ' ') return false;
            return true;
        }

        static bool EsTelefonoValido(string telefono) {
            if(string.IsNullOrWhiteSpace(telefono)) return false;
            if(telefono.Length < 7 || telefono.Length > 15) return false;
            foreach(char c in telefono) if(!char.IsDigit(c)) return false;
            return true;
        }
    }
}
