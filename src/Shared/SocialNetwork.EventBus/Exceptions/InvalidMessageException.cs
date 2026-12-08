namespace SocialNetwork.EventBus.Exceptions;

public sealed class InvalidMessageException(string message, Exception? inner = null)
    : Exception(message, inner);