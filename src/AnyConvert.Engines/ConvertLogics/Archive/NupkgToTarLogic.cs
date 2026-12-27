using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → TAR.</summary>
public sealed class NupkgToTarLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to TAR";
}
