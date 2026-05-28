using System.IO;
using System.Text.Json.Serialization;
using W2ScriptMerger.Tools;

namespace W2ScriptMerger.Models;

// ReSharper disable InconsistentNaming
internal class AppConfig
{
    public string? GamePath { get; set; }
    public string? RuntimeDataPath { get; set; }
    public string? UserContentPath { get; set; }
    public string? LastModDirectory { get; set; }
    public bool PromptForUnknownInstallLocation { get; set; }

    [JsonIgnore]
    public string ModStagingPath => Path.Combine(RuntimeDataPath ?? string.Empty, Constants.MOD_SCRIPTS_FOLDER);
    [JsonIgnore]
    public string GameScriptsPath => Path.Combine(RuntimeDataPath ?? string.Empty, Constants.GAME_SCRIPTS_FOLDER);
    [JsonIgnore]
    public string ModScriptsPath => Path.Combine(RuntimeDataPath ?? string.Empty, Constants.MOD_SCRIPTS_FOLDER);
}

public enum InstallLocation
{
    Unknown = 0,
    CookedPC = 1,
    UserContent = 2
}
