using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → JPEG XL.</summary>
public sealed class XbmToJxlLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to JPEG XL";
}
