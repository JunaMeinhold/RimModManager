namespace RimModManager.RimWorld.SteamDB
{
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class SteamDatabase
    {
        [JsonPropertyName("timestamp")]
        public long Version { get; set; }

        [JsonPropertyName("database")]
        public Dictionary<long, WorkshopEntry> Entries { get; set; } = [];

        public IEnumerable<ModReference> EnumerateDependencies(RimMod mod, IReadOnlyDictionary<long, RimMod> steamIdToMod)
        {
            if (mod.SteamId == null) yield break;

            if (Entries.TryGetValue(mod.SteamId.Value, out var entry))
            {
                foreach (var dependency in entry.Dependencies)
                {
                    yield return ModReference.BuildRef(dependency.Key, steamIdToMod, ModReferenceDirection.LoadAfter, ModReferenceSource.SteamRules, true);
                }
            }
        }

        private static SteamDatabase? instance;

        public static SteamDatabase Instance
        {
            get => instance ??= Load(DatabaseUpdater.SteamRulesPath);
        }

        public static void ResetInstance()
        {
            instance = null;
        }

        public static SteamDatabase Load(string path)
        {
            if (!File.Exists(path)) return new();
            using var fs = File.OpenRead(path);
            return JsonSerializer.Deserialize(fs, SteamDatabaseSourceGenerationContext.Default.SteamDatabase) ?? new();
        }
    }
}