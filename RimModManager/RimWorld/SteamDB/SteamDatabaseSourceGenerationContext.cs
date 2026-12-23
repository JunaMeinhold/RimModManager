namespace RimModManager.RimWorld.SteamDB
{
    using System.Text.Json.Serialization;

    [JsonSourceGenerationOptions(NumberHandling = JsonNumberHandling.AllowReadingFromString)]
    [JsonSerializable(typeof(SteamDatabase))]
    internal partial class SteamDatabaseSourceGenerationContext : JsonSerializerContext
    {
    }
}
