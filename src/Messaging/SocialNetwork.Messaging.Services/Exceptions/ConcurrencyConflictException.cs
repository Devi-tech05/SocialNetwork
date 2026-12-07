namespace SocialNetwork.Messaging.Services.Exceptions;

public class ConcurrencyConflictException(string message, Exception innerException)
    : Exception(message, innerException);
