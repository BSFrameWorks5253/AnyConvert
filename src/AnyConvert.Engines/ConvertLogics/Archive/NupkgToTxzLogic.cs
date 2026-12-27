using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → TAR.XZ.</summary>
public sealed class NupkgToTxzLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to TAR.XZ";
}
