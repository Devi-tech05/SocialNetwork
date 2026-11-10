namespace SocialNetwork.Profile.Services.Exceptions
{
    public class RequestValidateException(IReadOnlyDictionary<string, string[]> errors) : Exception("Request validation failed.")
    {
        public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
    }
}
