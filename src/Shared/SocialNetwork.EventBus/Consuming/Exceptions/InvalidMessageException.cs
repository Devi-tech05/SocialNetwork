namespace SocialNetwork.EventBus.Consuming;

public sealed class InvalidMessageException(string message, Exception? inner = null)
    : Exception(message, inner);