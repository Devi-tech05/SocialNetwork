namespace SocialNetwork.Profile.Services.Exceptions;

public class DuplicateKeyException(string message, Exception innerException)
    : Exception(message, innerException);
