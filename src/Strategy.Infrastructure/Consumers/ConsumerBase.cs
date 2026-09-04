using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client.Events;
using Strategy.Infrastructure.Interfaces;

namespace Strategy.Infrastructure.Consumers;

public abstract class ConsumerBase<TMessage>(
    IRabbitMqConnection rabbitMqConnection
) : BackgroundService where TMessage : class
{
    private readonly IRabbitMqConnection _rabbitMqConnection = rabbitMqConnection;

    protected abstract string QueueName { get; }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var messageChannel = await _rabbitMqConnection.CreateChannelAsync(cancellationToken);

        await messageChannel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken
        );

        Console.WriteLine("Waiting message [*]");

        var asyncConsumer = new AsyncEventingBasicConsumer(messageChannel);

        asyncConsumer.ReceivedAsync += async (_, deliveryEventArgs) =>
        {
            var body = deliveryEventArgs.Body.ToArray();
            var serializedMessage = Encoding.UTF8.GetString(body);

            try
            {
                var deserializedMessage = JsonSerializer.Deserialize<TMessage>(serializedMessage)
                    ?? throw new FormatException(
                        $"Formato de mensagem inválido. Esperado: {typeof(TMessage).Name}");

                Console.WriteLine($"[*] Received {deserializedMessage}");

                await HandleAsync(deserializedMessage, cancellationToken);

                await messageChannel.BasicAckAsync(
                    deliveryEventArgs.DeliveryTag,
                    multiple: false,
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                await messageChannel.BasicNackAsync(
                    deliveryEventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken: cancellationToken);
            }
        };

        await messageChannel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumerTag: "Strategy.Consumer",
            noLocal: false,
            exclusive: false,
            arguments: null,
            consumer: asyncConsumer,
            cancellationToken: cancellationToken);
    }

    protected abstract Task HandleAsync(TMessage message, CancellationToken cancellationToken);
}