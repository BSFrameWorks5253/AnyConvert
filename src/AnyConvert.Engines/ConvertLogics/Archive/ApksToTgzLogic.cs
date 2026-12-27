using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → TAR.GZ.</summary>
public sealed class ApksToTgzLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to TAR.GZ";
}
