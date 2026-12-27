using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → JPEG XL.</summary>
public sealed class RasToJxlLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to JPEG XL";
}
