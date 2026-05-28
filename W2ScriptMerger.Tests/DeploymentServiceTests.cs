using System.IO;
using System.Text.Json;
using W2ScriptMerger.Models;
using W2ScriptMerger.Services;
using W2ScriptMerger.Tests.Infrastructure;

namespace W2ScriptMerger.Tests;

public class DeploymentServiceTests : IDisposable
{
    private readonly TestArtifactScope _scope = TestArtifactScope.Create(nameof(DeploymentServiceTests));
    private readonly DeploymentService _deploymentService;
    private readonly ConfigService _configService;
    private readonly string _gamePath;

    public DeploymentServiceTests()
    {
        var runtimePath = _scope.CreateSubdirectory("runtime");
        _gamePath = _scope.CreateSubdirectory("game");
        var userContentPath = _scope.CreateSubdirectory("user_content");

        // Set up a dummy game structure
        Directory.CreateDirectory(Path.Combine(_gamePath, "bin"));
        File.WriteAllText(Path.Combine(_gamePath, "bin", "witcher2.exe"), "dummy");
        Directory.CreateDirectory(Path.Combine(_gamePath, "CookedPC"));

        var options = new JsonSerializerOptions { WriteIndented = true };
        _configService = new ConfigService(options)
        {
            RuntimeDataPath = runtimePath,
            GamePath = _gamePath,
            UserContentPath = userContentPath
        };

        var extractionService = new ScriptExtractionService(_configService);
        _deploymentService = new DeploymentService(_configService, extractionService);
    }

    public void Dispose() => _scope.Dispose();

    [Fact]
    public void DeployMod_ShouldSkipMergedAndContributorArchives()
    {
        // Arrange
        var mod = new ModArchive
        {
            SourcePath = @"C:\Mods\MyMod.zip",
            ModInstallLocation = InstallLocation.CookedPC,
            Files =
            [
                new GameFile { RelativePath = "CookedPC\\base_scripts.dzip" }, // Should be skipped by mergedDzipNames
                new GameFile { RelativePath = "CookedPC\\mod_added.dzip" }, // Should be skipped by contributorArchives
                new GameFile { RelativePath = "CookedPC\\other.xml" }
            ]
        };
        // In reality, extraction service sets StagingPath
        mod.StagingPath = Path.Combine(_configService.ModStagingPath, mod.ModName);

        // Create the staging file for the one we expect to deploy
        // Note: mod.StagingPath already includes mod name.
        // DeploymentService.DeployMod uses: Path.Combine(mod.StagingPath, file.RelativePath.ToSystemPath())
        // So we need to put it at mod.StagingPath + CookedPC\other.xml
        var stagingPath = Path.Combine(mod.StagingPath, "CookedPC", "other.xml");
        Directory.CreateDirectory(Path.GetDirectoryName(stagingPath)!);
        File.WriteAllText(stagingPath, "xml content");

        var mergedDzipNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "base_scripts.dzip" };
        var contributorArchives = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "CookedPC\\mod_added.dzip" };

        // Act
        _deploymentService.DeployMod(mod, mergedDzipNames, contributorArchives);

        // Assert
        var cookedPC = Path.Combine(_gamePath, "CookedPC");

        Assert.False(File.Exists(Path.Combine(cookedPC, "base_scripts.dzip")), "base_scripts.dzip should have been skipped (merged)");
        Assert.False(File.Exists(Path.Combine(cookedPC, "mod_added.dzip")), "mod_added.dzip should have been skipped (contributor)");
        Assert.True(File.Exists(Path.Combine(cookedPC, "other.xml")), "other.xml should have been deployed");
    }
}
