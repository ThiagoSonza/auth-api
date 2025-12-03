using Confluent.Kafka;

namespace SharedKernel;

public record AppSettings
{
    public UrlOptions Urls { get; init; } = default!;
    public EmailOptions Email { get; init; } = default!;
    public ConnectionStringsOptions ConnectionStrings { get; init; } = default!;
    public JwtOptions Jwt { get; init; } = default!;
    public TelemetryOptions Telemetry { get; init; } = default!;
    public KafkaConfig Kafka { get; init; } = default!;
}

public record UrlOptions(string UrlFrontend);
public record EmailOptions(string Host, string Port, string Username, string Password);
public record ConnectionStringsOptions(string DefaultConnection);
public record JwtOptions(string Secret, string Issuer, string Audience, int ExpiryMinutes);
public record TelemetryOptions(string MinimumLevel, string Endpoint);
public record KafkaConfig(KafkaConnectionConfig Connection, KafkaRetryConfig Retry, IEnumerable<KafkaInboundConfig> Consumers = null!, IEnumerable<KafkaOutboundConfig> Producers = null!);
public record KafkaConnectionConfig(string BootstrapServers, string GroupId, SecurityProtocol SecurityProtocol, string? Username, string? Password);
public record KafkaInboundConfig(string? Topic, string MessageType, int? AutoOffsetReset);
public record KafkaOutboundConfig(string? Topic, string MessageType, int? AutoOffsetReset);
public record KafkaRetryConfig(int Tentativas, int TempoEntreTentativasEmSegundos);