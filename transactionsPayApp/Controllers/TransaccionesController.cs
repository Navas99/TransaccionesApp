using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using transactionsPayApp.Data;
using transactionsPayApp.Models;

namespace transactionsPayApp.Controllers
{
    public class TransaccionesController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly TransaccionesDbContext _context;
        private readonly string _connectionString;
        private readonly string _queueName;

        public TransaccionesController(TransaccionesDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

            _connectionString = _configuration["AzureServiceBus:ConnectionString"]!;
            _queueName = _configuration["AzureServiceBus:QueueName"]!;
        }

        //VIEWS
        public IActionResult Index() => View();
        public IActionResult Estadisticas() => View();


        // Crear transacción 
        [HttpPost]
        public async Task<IActionResult> EnviarTransaccionAjax([FromBody] TransaccionDTO t)
        {
            if (!Enum.TryParse<TipoTransaccion>(t.TipoTransaccion, out var tipo))
                return BadRequest("Tipo de transacción inválido");

            var transaccion = new Transaccion
            {
                Monto = t.Monto,
                TipoTransaccion = tipo,
                CuentaDestino = t.CuentaDestino,
                DetallesAdicionales = t.DetallesAdicionales,
                Estado = EstadoTransaccion.Pendiente,
                FechaCreacion = DateTime.Now
            };

            _context.Transacciones.Add(transaccion);
            await _context.SaveChangesAsync();

            // Enviar mensaje a Azure Service Bus
            await using var client = new ServiceBusClient(_connectionString);
            var sender = client.CreateSender(_queueName);

            var messageBody = new MensajeTransaccion
            {
                TransaccionId = transaccion.TransaccionId,
                Monto = transaccion.Monto,
                TipoTransaccion = transaccion.TipoTransaccion,
                CuentaDestino = transaccion.CuentaDestino
            };

            var message = new ServiceBusMessage(JsonSerializer.Serialize(messageBody));
            await sender.SendMessageAsync(message);


            return Ok(new { success = true });
        }


        // Obtener transacciones
        [HttpGet]
        public IActionResult ObtenerTransacciones()
        {
            // Traemos todo con Include, luego proyectamos en memoria
            var data = _context.Transacciones
                .Include(t => t.Eventos)
                .Include(t => t.Notificacion)
                .OrderByDescending(t => t.FechaCreacion)
                .AsEnumerable()
                .Select(t => new
                {
                    t.TransaccionId,
                    Monto = t.Monto,
                    TipoTransaccion = t.TipoTransaccion.ToString(),
                    Estado = t.Estado.ToString(),
                    FechaCreacion = t.FechaCreacion.ToString("g"),
                    FechaProcesamiento = t.FechaProcesamiento?.ToString("g") ?? "-",
                    Evento = t.Eventos?.OrderByDescending(e => e.FechaEvento).FirstOrDefault()?.TipoEvento ?? "-",
                    Notificacion = t.Notificacion != null ? t.Notificacion.EstadoNotificacion.ToString() : "-"
                })
                .ToList();

            return Json(data);
        }


        // Estadísticas para dashboard
        [HttpGet]
        public IActionResult EstadisticasData()
        {
            var data = _context.Transacciones.ToList();

            return Json(new
            {
                total = data.Count,
                pendientes = data.Count(x => x.Estado == EstadoTransaccion.Pendiente),
                exitosas = data.Count(x => x.Estado == EstadoTransaccion.Exitosa),
                fallidas = data.Count(x => x.Estado == EstadoTransaccion.Fallida)
            });
        }


        // Auditoría
        [HttpGet]
        public IActionResult EventosAuditoria()
        {
            var eventos = _context.EventosTransaccion
                .Include(e => e.Transaccion)
                .OrderByDescending(e => e.FechaEvento)
                .Take(20)
                .AsEnumerable()
                .Select(e => new
                {
                    e.TransaccionId,
                    e.TipoEvento,
                    e.Descripcion,
                    FechaEvento = e.FechaEvento.ToString("g")
                })
                .ToList();

            return Json(eventos);
        }


        // DLQ Contador
        [HttpGet]
        public async Task<IActionResult> ContarDLQ()
        {
            await using var client = new ServiceBusClient(_connectionString);
            var receiver = client.CreateReceiver(
                _queueName,
                new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter }
            );

            var messages = await receiver.PeekMessagesAsync(20);
            return Json(new { count = messages.Count });
        }

        //Reintentar DLQ
        [HttpPost]
        public async Task<IActionResult> ReintentarDLQ()
        {
            await using var client = new ServiceBusClient(_connectionString);

            var dlq = client.CreateReceiver(
                _queueName,
                new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter }
            );
            var sender = client.CreateSender(_queueName);

            var messages = await dlq.ReceiveMessagesAsync(10);

            foreach (var m in messages)
            {
                await sender.SendMessageAsync(new ServiceBusMessage(m.Body));
                await dlq.CompleteMessageAsync(m);
            }

            return Ok();
        }

    }
}

