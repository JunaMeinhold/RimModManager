namespace RimModManager.RimWorld.SteamDB
{
    using System.Text.Json.Serialization;

    public class WorkshopEntry
    {
        [JsonPropertyName("url")]
        public string Url { get; set; } = null!;

        [JsonPropertyName("packageId")]
        public string PackageId { get; set; } = null!;

        [JsonPropertyName("gameVersions")]
        public List<string> GameVersions { get; set; } = [];

        [JsonPropertyName("steamName")]
        public string SteamName { get; set; } = null!;

        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("authors")]
        public string Authors { get; set; } = null!;

        [JsonPropertyName("dependencies")]
        public Dictionary<long, Dependency> Dependencies { get; set; } = [];
    }
}
