namespace SocialNetwork.Profile.Entities.Exceptions;

public class DuplicateKeyException(string message, Exception innerException)
    : Exception(message, innerException);
