using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → TAR.GZ.</summary>
public sealed class ZxpToTgzLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to TAR.GZ";
}
