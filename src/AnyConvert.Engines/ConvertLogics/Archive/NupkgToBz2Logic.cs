using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → BZ2.</summary>
public sealed class NupkgToBz2Logic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to BZ2";
}
