namespace SocialNetwork.Profile.Application.Exceptions;

public class DuplicateKeyException(string message, Exception innerException)
    : Exception(message, innerException);
