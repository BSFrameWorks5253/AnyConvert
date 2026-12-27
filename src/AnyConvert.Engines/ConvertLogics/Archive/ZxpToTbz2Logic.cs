using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → TAR.BZ2.</summary>
public sealed class ZxpToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to TAR.BZ2";
}
