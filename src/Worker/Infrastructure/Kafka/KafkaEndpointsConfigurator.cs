using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using SharedKernel;
using Silverback.Messaging.Configuration;

namespace Worker.Infrastructure.Kafka;

public class KafkaEndpointsConfigurator(IOptions<AppSettings> settings) : IEndpointsConfigurator
{
    private readonly AppSettings settings = settings.Value;

    public void Configure(IEndpointsConfigurationBuilder builder)
    {
        var kafkaConfig = settings.Kafka;

        builder.AddKafkaEndpoints(endpoints =>
        {
            endpoints.Configure(config =>
            {
                config.BootstrapServers = kafkaConfig.Connection.BootstrapServers;
                config.SecurityProtocol = kafkaConfig.Connection.SecurityProtocol;
            });

            foreach (var inbound in kafkaConfig.Consumers)
            {
                if (string.IsNullOrEmpty(inbound.Topic) || string.IsNullOrEmpty(inbound.MessageType))
                    continue;

                var type = KafkaClientConfigExtensions.GetMessageType(inbound.MessageType);
                if (type is null)
                    continue;

                endpoints.AddInbound(endpoint => endpoint
                    .SkipNullMessages()
                    .ConsumeFrom(inbound.Topic)
                    .DeserializeJson(json => json.UseFixedType(type).WithOptions(new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }))
                    .Configure(config =>
                    {
                        config.GroupId = kafkaConfig.Connection.GroupId!;
                        config.AutoOffsetReset = AutoOffsetReset.Earliest;
                    })
                    .OnError(policy =>
                    {
                        policy
                            .Retry(kafkaConfig.Retry.Tentativas,
                                TimeSpan.FromSeconds(kafkaConfig.Retry.TempoEntreTentativasEmSegundos))
                            .ThenMoveToKafkaTopic(m => m.ProduceTo($"{inbound.Topic}_ERROR"))
                            .ThenSkip();
                    }));
            }
        });
    }
}