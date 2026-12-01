using Silverback.Configuration;
using Silverback.Messaging.Configuration;
using Worker.Infrastructure.Kafka;
using Worker.ManageUserContext.Password.ForgotPassword;

namespace Worker.Infrastructure.Extensions;

public static class KafkaSetup
{
    public static IServiceCollection AddKafka(this IServiceCollection services)
    {
        services
            .AddSilverback()
            .WithConnectionToMessageBroker(options => options.AddKafka())
            .AddBrokerClientsConfigurator<BrokerClientsConfigurator>()
            .AddScopedSubscriber<ForgotPasswordConsumer>();

        return services;
    }
}
