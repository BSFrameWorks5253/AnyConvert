using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → TAR.XZ.</summary>
public sealed class ZxpToTxzLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to TAR.XZ";
}
