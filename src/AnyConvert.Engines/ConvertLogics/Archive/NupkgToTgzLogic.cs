using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → TAR.GZ.</summary>
public sealed class NupkgToTgzLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to TAR.GZ";
}
