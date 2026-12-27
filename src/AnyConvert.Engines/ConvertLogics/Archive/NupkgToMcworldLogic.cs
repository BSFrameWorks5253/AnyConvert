using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → Minecraft world.</summary>
public sealed class NupkgToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to Minecraft world";
}
