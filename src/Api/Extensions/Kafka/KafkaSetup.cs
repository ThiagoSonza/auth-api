namespace Api.Extensions.Kafka;

public static class KafkaSetup
{
    public static IServiceCollection AddKafka(this IServiceCollection services)
    {
        services
            .AddSilverback()
            .WithConnectionToMessageBroker(options => options.AddKafka())
            .AddEndpointsConfigurator<KafkaEndpointsConfigurator>();

        return services;
    }
}