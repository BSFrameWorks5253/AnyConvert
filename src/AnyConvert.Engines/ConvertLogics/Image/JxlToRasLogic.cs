using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → Sun Raster.</summary>
public sealed class JxlToRasLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to Sun Raster";
}
