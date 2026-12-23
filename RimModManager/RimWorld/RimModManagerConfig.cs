namespace RimModManager.RimWorld
{
    using Hexa.NET.Logging;
    using System;
    using System.Diagnostics;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class RimModManagerConfig
    {
        public static readonly string DefaultConfigPath = Path.Combine(Paths.AppDataFolder, "config.json");
        private string? localModsFolder;

        public string? GameFolder { get; set; }

        public string? GameConfigFolder { get; set; }

        public string? SteamModFolder { get; set; }

        [JsonIgnore]
        public string? LocalModsFolder => localModsFolder ??= GameFolder == null ? null : Path.Combine(GameFolder!, "Mods");

        public DateTime DatabaseLastUpdated { get; set; } = DateTime.MinValue;

        public DateTime NoVersionWarnLastUpdated { get; set; } = DateTime.MinValue;

        public bool CheckPaths()
        {
            if (!Directory.Exists(GameFolder))
            {
                return false;
            }

            if (!Directory.Exists(GameConfigFolder))
            {
                return false;
            }

            if (!Directory.Exists(SteamModFolder))
            {
                return false;
            }

            if (!File.Exists(GetGameExecutablePath(GameFolder)))
            {
                return false;
            }

            if (!File.Exists(Path.Combine(GameConfigFolder, "ModsConfig.xml")))
            {
                return false;
            }

            return true;
        }

        private static string GetGameExecutablePath(string gameFolder)
        {
            var path = Path.Combine(gameFolder, "RimWorld.exe");
            if (File.Exists(path))
            {
                return path;
            }

            return Path.Combine(gameFolder, "RimWorldWin64.exe");
        }

        public static RimModManagerConfig Load(out bool isNew)
        {
            return Load(DefaultConfigPath, out isNew);
        }

        public static RimModManagerConfig Load(string path, out bool isNew)
        {
            if (!File.Exists(path))
            {
                isNew = true;
                return new();
            }

            isNew = false;
            using var fs = File.OpenRead(path);
            RimModManagerConfig? config = (RimModManagerConfig?)JsonSerializer.Deserialize(fs, typeof(RimModManagerConfig), RimModManagerConfigGenerationContext.Default);
            if (config == null)
            {
                config = new();
                isNew = true;
            }

            return config;
        }

        public void Save()
        {
            Save(DefaultConfigPath);
        }

        public void Save(string path)
        {
            using var fs = File.Create(path);
            JsonSerializer.Serialize(fs, this, typeof(RimModManagerConfig), RimModManagerConfigGenerationContext.Default);
        }

        public static RimModManagerConfig Default = null!;

        public RimModManagerConfig()
        {
            Default ??= this;
        }

        public void LaunchGame()
        {
            if (!Directory.Exists(GameFolder)) return;
            var gameAppPath = GetGameExecutablePath(GameFolder);
            if (!File.Exists(gameAppPath)) return;
            try
            {
                ProcessStartInfo processStartInfo = new(gameAppPath);
                processStartInfo.UseShellExecute = true;
                processStartInfo.CreateNoWindow = false;
                processStartInfo.WindowStyle = ProcessWindowStyle.Normal;

                Process.Start(processStartInfo);
            }
            catch (Exception ex)
            {
                LoggerFactory.General.Error("Failed to launch game.");
                LoggerFactory.General.Log(ex);
            }
        }
    }
}