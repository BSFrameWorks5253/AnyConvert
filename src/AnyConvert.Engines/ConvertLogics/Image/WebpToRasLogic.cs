using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → Sun Raster.</summary>
public sealed class WebpToRasLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to Sun Raster";
}
