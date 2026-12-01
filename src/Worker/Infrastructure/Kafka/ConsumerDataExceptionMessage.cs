namespace Worker.Infrastructure.Kafka;

public record ConsumerDataExceptionMessage(object? Message, string Exception, string Trace);