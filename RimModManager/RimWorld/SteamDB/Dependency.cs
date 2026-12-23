namespace RimModManager.RimWorld.SteamDB
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(DependencyConverter))]
    public struct Dependency
    {
        public string Name { get; set; }

        public string Url { get; set; }
    }
}
