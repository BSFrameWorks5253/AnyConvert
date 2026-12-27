using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → BZ2.</summary>
public sealed class ZxpToBz2Logic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to BZ2";
}
