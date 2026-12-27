using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → 7Z.</summary>
public sealed class NupkgToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to 7Z";
}
