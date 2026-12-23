namespace RimModManager.RimWorld.SteamDB
{
    using System.Text.Json;
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(DependencyConverter))]
    public struct Dependency
    {
        public string Name { get; set; }

        public string Url { get; set; }
    }

    public class DependencyConverter : JsonConverter<Dependency>
    {
        public override Dependency Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            Dependency dependency = new();
            if (reader.TokenType != JsonTokenType.StartArray)
            {
                reader.Skip();
                return dependency;
            }

            int index = 0;
            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            {
                if (index == 0)
                {
                    dependency.Name = reader.GetString()!;
                }
                else if (index == 1)
                {
                    dependency.Url = reader.GetString()!;
                }
                else
                {
                    reader.Skip();
                }
                index++;
            }

            return dependency;
        }

        public override void Write(Utf8JsonWriter writer, Dependency value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            writer.WriteStringValue(value.Name);
            writer.WriteStringValue(value.Url);
            writer.WriteEndArray();
        }
    }
}
