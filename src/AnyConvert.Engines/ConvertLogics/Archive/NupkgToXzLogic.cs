using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → XZ.</summary>
public sealed class NupkgToXzLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to XZ";
}
