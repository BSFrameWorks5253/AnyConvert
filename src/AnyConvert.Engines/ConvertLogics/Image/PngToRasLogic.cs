using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → Sun Raster.</summary>
public sealed class PngToRasLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to Sun Raster";
}
