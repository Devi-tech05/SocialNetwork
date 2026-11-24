using System.Text.Json;
using System.Text.Json.Serialization;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public static class IntegrationJson
{
    public static JsonSerializerOptions Options { get; } = CreateOptions();

    public static T Deserialize<T>(IncomingMessage message) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(message.Body.Span, Options)
                ?? throw new InvalidMessageException($"The '{message.RoutingKey}' message has an empty body.");
        }
        catch (JsonException ex)
        {
            throw new InvalidMessageException($"The '{message.RoutingKey}' message is not a valid {typeof(T).Name}.", ex);
        }
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true
        };

        options.Converters.Add(new JsonStringEnumConverter());
        options.MakeReadOnly(populateMissingResolver: true);

        return options;
    }
}
