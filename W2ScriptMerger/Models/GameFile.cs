using System.IO;

namespace W2ScriptMerger.Models;

public class GameFile
{
    public string RelativePath { get; init; } = string.Empty;
    public string Name => Path.GetFileName(RelativePath);
    public FileType Type => RelativePath.EndsWith(".dzip", StringComparison.OrdinalIgnoreCase) ? FileType.Dzip :
                            RelativePath.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) ? FileType.Xml :
                            RelativePath.EndsWith(".w2strings", StringComparison.OrdinalIgnoreCase) ? FileType.Strings :
                            FileType.Other;
}

public enum FileType
{
    Dzip = 1,        // .dzip archives
    Xml = 2,         // .xml files
    Strings = 3,     // .w2strings localization
    Other = 4        // Other files
}
