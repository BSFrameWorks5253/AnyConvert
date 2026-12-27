using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → Sun Raster.</summary>
public sealed class GifToRasLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to Sun Raster";
}
