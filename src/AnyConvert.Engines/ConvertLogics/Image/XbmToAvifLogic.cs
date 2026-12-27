using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → AVIF.</summary>
public sealed class XbmToAvifLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to AVIF";
}
