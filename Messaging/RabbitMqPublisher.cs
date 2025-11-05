using RabbitMQ.Client;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Configuration;
using TesteApp.Entities;

namespace TesteApp.Messaging
{
    public class RabbitMqPublisher : IMessagePublisher, IDisposable
    {
        private readonly IConnection _connection;
        private readonly string _queueName;

        public RabbitMqPublisher(IConfiguration config)
        {
            var factory = new ConnectionFactory()
            {
                HostName = config["RabbitMQ:Host"] ?? "rabbitmq",
                UserName = config["RabbitMQ:User"] ?? "guest",
                Password = config["RabbitMQ:Password"] ?? "guest"
            };

            _connection = factory.CreateConnection();
            _queueName = config["RabbitMQ:Queue"] ?? "product_created";
        }

        public void PublishProductCreated(Product p)
        {
            using var channel = _connection.CreateModel();
            channel.QueueDeclare(queue: _queueName, durable: false, exclusive: false, autoDelete: false);

            var body = JsonSerializer.SerializeToUtf8Bytes(p);
            channel.BasicPublish(exchange: "", routingKey: _queueName, body: body);
        }

        public void Dispose()
        {
            try { _connection?.Dispose(); } catch { }
        }
    }
}
