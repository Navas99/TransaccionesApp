using Azure.Messaging.ServiceBus;

namespace transactionsPayApp.Services
{
    public class AuditoriaService : BackgroundService
    {
        private readonly IConfiguration _config;

        public AuditoriaService(IConfiguration config)
        {
            _config = config;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var client = new ServiceBusClient(_config["AzureServiceBus:ConnectionString"]);

            var receiver = client.CreateReceiver(
                _config["AzureServiceBus:TopicName"],
                "Auditoria" 
            );

            while (!stoppingToken.IsCancellationRequested)
            {
                var message = await receiver.ReceiveMessageAsync();

                if (message != null)
                {
                    var json = message.Body.ToString();

                    Console.WriteLine($"[AUDITORIA] {json}");

                    await receiver.CompleteMessageAsync(message);
                }
            }
        }
    }
}
