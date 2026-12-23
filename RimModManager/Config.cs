namespace RimModManager
{
    using System.Text.Json.Serialization;

    public class Config
    {
    }

    [JsonSourceGenerationOptions]
    [JsonSerializable(typeof(Config))]
    public partial class ConfigJsonSerializationContext : JsonSerializerContext
    {
    }
}