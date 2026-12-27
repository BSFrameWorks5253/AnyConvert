using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → Minecraft pack.</summary>
public sealed class NupkgToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to Minecraft pack";
}
