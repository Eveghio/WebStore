using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Application.EventHandlers;
using NotificationService.Domain.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NotificationService.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public string Host { get; set; } = "localhost";
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
}

public sealed class RabbitMqConsumer : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RabbitMqConsumer> _logger;
    private readonly RabbitMqOptions _options;

    private IConnection? _connection;
    private IChannel? _channel;

    private const string OrderPlacedQueue = "order.placed";
    private const string UserRegisteredQueue = "user.registered";

    public RabbitMqConsumer(
        IServiceScopeFactory scopeFactory,
        ILogger<RabbitMqConsumer> logger,
        IOptions<RabbitMqOptions> options)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _options.Host,
            UserName = _options.Username,
            Password = _options.Password
        };

        _connection = await factory.CreateConnectionAsync(stoppingToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await DeclareAndConsumeAsync<OrderPlacedEvent>(
            OrderPlacedQueue, HandleOrderPlacedAsync, stoppingToken);

        await DeclareAndConsumeAsync<UserRegisteredEvent>(
            UserRegisteredQueue, HandleUserRegisteredAsync, stoppingToken);

        // Keep the background service alive until host shuts down
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task DeclareAndConsumeAsync<T>(
        string queue,
        Func<T, CancellationToken, Task> handler,
        CancellationToken ct)
    {
        await _channel!.QueueDeclareAsync(
            queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: ct);

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.Span);
                var @event = JsonSerializer.Deserialize<T>(json)!;

                await handler(@event, CancellationToken.None);

                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message from queue {Queue}", queue);
                await _channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);
            }
        };

        await _channel.BasicConsumeAsync(
            queue: queue,
            autoAck: false,
            consumer: consumer,
            cancellationToken: ct);
    }

    private async Task HandleOrderPlacedAsync(OrderPlacedEvent @event, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<OrderPlacedEventHandler>();
        await handler.HandleAsync(@event, ct);
    }

    private async Task HandleUserRegisteredAsync(UserRegisteredEvent @event, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<UserRegisteredEventHandler>();
        await handler.HandleAsync(@event, ct);
    }

    public override void Dispose()
    {
        if (_channel is not null) _channel.Dispose();
        if (_connection is not null) _connection.Dispose();
        base.Dispose();
    }
}