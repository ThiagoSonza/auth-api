using System.Text.Json;
using Microsoft.Extensions.Options;
using SharedKernel;
using Silverback.Configuration;
using Silverback.Messaging.Configuration;

namespace Worker.Infrastructure.Kafka;

public class BrokerClientsConfigurator(IOptions<KafkaConfig> kafkaConfigOptions) : IBrokerClientsConfigurator
{
    private const int CARACTERES_MAXIMO_EXCEPTION = 1000;

    public void Configure(BrokerClientsConfigurationBuilder builder)
    {
        builder.AddKafkaClients(clients =>
        {
            clients.WithBootstrapServers(kafkaConfigOptions.Value.Connection.BootstrapServers);
            clients.WithSecurityProtocol(kafkaConfigOptions.Value.Connection.SecurityProtocol);

            foreach (var inbound in kafkaConfigOptions.Value.Consumers)
            {
                var topic = inbound.Topic!;
                var topicError = $"{topic}-ERROR";

                clients.AddProducer(producer => producer
                    .Produce<ConsumerDataExceptionMessage>(endpoint => endpoint
                    .ProduceTo(topicError)
                    .DisableMessageValidation()));

                clients.AddConsumer(
                    consumer => consumer
                        .WithGroupId(kafkaConfigOptions.Value.Connection.GroupId)
                        .AutoResetOffsetToEarliest()
                        .Consume(
                            endpoint => endpoint
                                .ConsumeFrom(topic)
                                .DisableMessageValidation()
                                .DeserializeJson(json => json
                                    .UseModel(KafkaClientConfigExtensions.GetMessageType(inbound.MessageType)!)
                                    .Configure(configDeserialize =>
                                    {
                                        configDeserialize.PropertyNameCaseInsensitive = true;
                                        configDeserialize.AllowTrailingCommas = true;
                                        configDeserialize.ReadCommentHandling = JsonCommentHandling.Skip;
                                    }))
                                .OnError(policy => policy
                                    .Stop(stop => stop.Exclude<Exception>())
                                    .ThenRetry(kafkaConfigOptions.Value.Retry.Tentativas, policy =>
                                    {
                                        policy.WithInterval(TimeSpan.FromSeconds(kafkaConfigOptions.Value.Retry.TempoEntreTentativasEmSegundos));
                                        policy.ApplyTo<ApplicationException>();
                                    })

                                    .ThenMoveTo(topicError, policy =>
                                    {
                                        policy.Transform((transformAction, exception) =>
                                        {
                                            var stackTraceSerializada = JsonSerializer.Serialize(exception.StackTrace);
                                            var messageSerializada = JsonSerializer.Serialize(exception.Message);

                                            var message = new ConsumerDataExceptionMessage(
                                                transformAction?.Message,
                                                messageSerializada.Length > CARACTERES_MAXIMO_EXCEPTION
                                                    ? messageSerializada[..CARACTERES_MAXIMO_EXCEPTION]
                                                    : messageSerializada,
                                                stackTraceSerializada.Length > CARACTERES_MAXIMO_EXCEPTION
                                                    ? stackTraceSerializada[..CARACTERES_MAXIMO_EXCEPTION]
                                                    : stackTraceSerializada
                                                );

                                            transformAction?.CloneReplacingMessage(message);
                                        });
                                    })

                                    .ThenSkip()
                                )
                        )
                );
            }
        });
    }
}