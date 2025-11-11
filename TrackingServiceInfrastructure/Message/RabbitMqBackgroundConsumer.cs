using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace TrackingServiceInfrastructure.Message;

public class RabbitMqBackgroundConsumer : BackgroundService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<RabbitMqBackgroundConsumer> _logger;
        private IConnection? _connection;
        private IModel? _channel;

        public RabbitMqBackgroundConsumer(IConfiguration config, ILogger<RabbitMqBackgroundConsumer> logger)
        {
            _config = config;
            _logger = logger;
        }

        // ✅ this is where you add the retry logic
        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            int retries = 5;

            while (retries > 0)
            {
                try
                {
                    var factory = new ConnectionFactory
                    {
                        HostName = _config["RabbitMQ:Host"] ?? "localhost",
                        Port = int.Parse(_config["RabbitMQ:Port"] ?? "5672"),
                        UserName = _config["RabbitMQ:UserName"] ?? "guest",
                        Password = _config["RabbitMQ:Password"] ?? "guest"
                    };

                    _connection = factory.CreateConnection();
                    _channel = _connection.CreateModel();

                    _channel.QueueDeclare(
                        queue: _config["RabbitMQ:NotificationQueue"] ?? "shipment_status_updates",
                        durable: true,
                        exclusive: false,
                        autoDelete: false,
                        arguments: null
                    );

                    _logger.LogInformation("✅ Connected to RabbitMQ successfully!");
                    break;
                }
                catch (Exception ex)
                {
                    retries--;
                    _logger.LogWarning($"⚠️ RabbitMQ connection failed ({ex.Message}), retrying... ({5 - retries}/5)");
                    await Task.Delay(3000, cancellationToken); // Wait 3s before next attempt
                }
            }

            if (_connection == null)
            {
                _logger.LogError("❌ Could not connect to RabbitMQ after 5 attempts. Background consumer will not start.");
                return;
            }

            await base.StartAsync(cancellationToken);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (_channel == null)
                return Task.CompletedTask;

            var consumer = new EventingBasicConsumer(_channel);

            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                try
                {
                    var evt = JsonSerializer.Deserialize<ShipmentEvent>(message);
                    if (evt != null)
                    {
                        _logger.LogInformation($"📦 Shipment {evt.TrackingNumber} updated to {evt.Status} at {evt.Timestamp}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error processing RabbitMQ message.");
                }
            };

            _channel.BasicConsume(
                queue: _config["RabbitMQ:NotificationQueue"] ?? "shipment_status_updates",
                autoAck: true,
                consumer: consumer
            );

            _logger.LogInformation("📡 RabbitMQ consumer is now listening for messages...");
            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }

        private record ShipmentEvent
        {
            public int ShipmentId { get; set; }
            public string TrackingNumber { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string? Location { get; set; }
            public DateTimeOffset Timestamp { get; set; }
        }
    }