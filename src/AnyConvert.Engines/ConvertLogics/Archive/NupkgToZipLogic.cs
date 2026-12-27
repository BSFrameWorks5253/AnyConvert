using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → ZIP.</summary>
public sealed class NupkgToZipLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to ZIP";
}
