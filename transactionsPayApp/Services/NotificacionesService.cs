using Azure.Messaging.ServiceBus;

namespace transactionsPayApp.Services
{
    public class NotificacionesService : BackgroundService
    {
        private readonly IConfiguration _config;

        public NotificacionesService(IConfiguration config)
        {
            _config = config;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var client = new ServiceBusClient(_config["AzureServiceBus:ConnectionString"]);

            var receiver = client.CreateReceiver(
                _config["AzureServiceBus:TopicName"],
                "Notificaciones"
            );

            while (!stoppingToken.IsCancellationRequested)
            {
                var message = await receiver.ReceiveMessageAsync();

                if (message != null)
                {
                    var json = message.Body.ToString();

                    Console.WriteLine($"[EMAIL CLIENTE] {json}");

                    await receiver.CompleteMessageAsync(message);
                }
            }
        }
    }
}
