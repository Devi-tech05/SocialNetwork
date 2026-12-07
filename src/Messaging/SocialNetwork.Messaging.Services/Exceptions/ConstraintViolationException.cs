namespace SocialNetwork.Messaging.Services.Exceptions;

public class ConstraintViolationException(string message, Exception innerException)
    : Exception(message, innerException);
