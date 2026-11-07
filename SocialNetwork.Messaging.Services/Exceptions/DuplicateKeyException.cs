namespace SocialNetwork.Messaging.Services.Exceptions;

public class DuplicateKeyException(string message, Exception innerException)
    : Exception(message, innerException);
