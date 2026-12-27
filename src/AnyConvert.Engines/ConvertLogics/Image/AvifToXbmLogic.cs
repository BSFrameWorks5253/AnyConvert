using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → XBM.</summary>
public sealed class AvifToXbmLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to XBM";
}
