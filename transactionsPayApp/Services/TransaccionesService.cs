using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using transactionsPayApp.Data;
using transactionsPayApp.Models;

namespace transactionsPayApp.Service
{
    public class TransaccionesService :  BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;

        private readonly string _connectionString;
        private readonly string _queueName;
        private readonly string _topicName;

        public TransaccionesService(IServiceScopeFactory scopeFactory, IConfiguration configuration)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;

            _connectionString = _configuration["AzureServiceBus:ConnectionString"]!;
            _queueName = _configuration["AzureServiceBus:QueueName"]!;
            _topicName = _configuration["AzureServiceBus:TopicName"]!;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await using var client = new ServiceBusClient(_connectionString);
            var receiver = client.CreateReceiver(_queueName);
            var senderTopic = client.CreateSender(_topicName);

            while (!stoppingToken.IsCancellationRequested)
            {
                var message = await receiver.ReceiveMessageAsync();

                if (message == null) continue;

                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<TransaccionesDbContext>();

                try
                {
                    var json = message.Body.ToString();
                    var incoming = JsonSerializer.Deserialize<MensajeTransaccion>(json);

                    if (incoming == null)
                        throw new Exception("Transacción inválida");

                    var existente = await context.Transacciones
                        .Include(t => t.Eventos)
                        .Include(t => t.Notificacion)
                        .FirstOrDefaultAsync(t => t.TransaccionId == incoming.TransaccionId);

                    bool ok = new Random().Next(0, 2) == 1;

                    if (existente != null)
                    {
                        existente.Estado = ok ? EstadoTransaccion.Exitosa : EstadoTransaccion.Fallida;
                        existente.FechaProcesamiento = DateTime.Now;
                    }
                    else
                    {
                        existente = new Transaccion
                        {
                            TransaccionId = incoming.TransaccionId,
                            Monto = incoming.Monto,
                            TipoTransaccion = incoming.TipoTransaccion,
                            CuentaDestino = incoming.CuentaDestino,
                            Estado = ok ? EstadoTransaccion.Exitosa : EstadoTransaccion.Fallida,
                            FechaCreacion = DateTime.Now,
                            FechaProcesamiento = DateTime.Now
                        };

                        context.Transacciones.Add(existente);
                    }


                    // Crear evento
                    var evento = new EventoTransaccion
                    {
                        Transaccion = existente,
                        TipoEvento = ok ? "Transacción aprobada" : "Transacción fallida",
                        Descripcion = ok ? "Procesada correctamente" : "Error en validación",
                        FechaEvento = DateTime.Now
                    };

                    context.EventosTransaccion.Add(evento);

                    // Crear notificación solo si es exitosa y no tiene ya
                    if (ok && existente.Notificacion == null)
                    {
                        var notificacion = new Notificacion
                        {
                            Transaccion = existente,
                            EmailCliente = "cliente@email.com",
                            EstadoNotificacion = EstadoNotificacion.Enviado,
                            FechaEnvio = DateTime.Now
                        };

                        context.Notificaciones.Add(notificacion);
                    }

                    await context.SaveChangesAsync();

                    // Enviar evento al Topic
                    var eventoJson = JsonSerializer.Serialize(evento);
                    await senderTopic.SendMessageAsync(new ServiceBusMessage(eventoJson));

                    // Completar mensaje
                    await receiver.CompleteMessageAsync(message);
                }
                catch (Exception ex)
                {
                    // Enviar a DLQ
                    await receiver.DeadLetterMessageAsync(message, ex.Message);
                }
            }
        }

    }
}
