using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → Sun Raster.</summary>
public sealed class BmpToRasLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to Sun Raster";
}
