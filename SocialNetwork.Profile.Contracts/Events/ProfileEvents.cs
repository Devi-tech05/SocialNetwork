namespace SocialNetwork.Profile.Contracts.Events
{
    // RabbitMQ-ს საჯარო კონტრაქტი: Profile აქ აქვეყნებს, Messaging და Posts ამ key-ებზე აკეთებენ bind-ს.
    public static class ProfileEvents
    {
        public const string Exchange = "profile.events";

        public const string ProfileUpdated = "profile.updated";
    }
}
