using Microsoft.Extensions.Options;
using SharedKernel;
using Silverback.Messaging.Configuration;

namespace Api.Extensions.Kafka;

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

            foreach (var outbound in kafkaConfig.Producers)
            {
                if (string.IsNullOrEmpty(outbound.Topic) || string.IsNullOrEmpty(outbound.MessageType))
                    continue;

                var type = KafkaClientConfigExtensions.GetMessageType(outbound.MessageType);
                if (type is null)
                    continue;

                endpoints.AddOutbound(type, ep => ep.ProduceTo(outbound.Topic));
            }
        });
    }
}