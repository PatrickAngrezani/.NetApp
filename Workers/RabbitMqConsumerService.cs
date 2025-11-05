using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;
using System.Text;
using TesteApp.Entities;
using Microsoft.Extensions.Configuration;

namespace TesteApp.Workers
{
    public class RabbitMqConsumerService : BackgroundService
    {
        private readonly IConfiguration _config;

        public RabbitMqConsumerService(IConfiguration config) { _config = config; }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory()
            {
                HostName = _config["RabbitMQ:Host"] ?? "rabbitmq",
                UserName = _config["RabbitMQ:User"] ?? "guest",
                Password = _config["RabbitMQ:Password"] ?? "guest"
            };

            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();
            var queue = _config["RabbitMQ:Queue"] ?? "product_created";
            channel.QueueDeclare(queue: queue, durable: false, exclusive: false, autoDelete: false);

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (model, ea) =>
            {
                var bytes = ea.Body.ToArray();
                var product = JsonSerializer.Deserialize<Product>(bytes);
                Console.WriteLine($"[Consumer] Received product event: {product?.Name} (id={product?.Id})");
                // TODO: handle event (analytics, sync, notifications)
            };

            channel.BasicConsume(queue: queue, autoAck: true, consumer: consumer);
            return Task.CompletedTask;
        }
    }
}
