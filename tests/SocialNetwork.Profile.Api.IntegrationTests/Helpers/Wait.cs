namespace SocialNetwork.Profile.Api.IntegrationTests.Helpers;

public static class Wait
{
    // ასინქრონულ შედეგს ველოდებით მაქსიმუმ 5 წამი
    public static async Task<T> UntilAsync<T>(Func<Task<T?>> attempt, string what)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (DateTime.UtcNow < deadline)
        {
            var result = await attempt();
            if (result is not null)
            {
                return result;
            }
            await Task.Delay(200);
        }
        throw new TimeoutException($"{what} did not appear within 5 seconds.");
    }
}
