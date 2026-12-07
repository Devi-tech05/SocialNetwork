namespace SocialNetwork.Auth.Entities.Exceptions;

public class DuplicateKeyException(string message, Exception innerException)
    : Exception(message, innerException);