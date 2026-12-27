using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → JPEG XL.</summary>
public sealed class CalToJxlLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to JPEG XL";
}
