using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → Sun Raster.</summary>
public sealed class TgaToRasLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to Sun Raster";
}
