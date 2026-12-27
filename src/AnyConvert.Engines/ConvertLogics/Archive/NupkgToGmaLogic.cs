using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → Garry's Mod addon (GMA).</summary>
public sealed class NupkgToGmaLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to Garry's Mod addon (GMA)";
}
