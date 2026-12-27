using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → TAR.XZ.</summary>
public sealed class ApksToTxzLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to TAR.XZ";
}
