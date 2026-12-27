using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → Sun Raster.</summary>
public sealed class AvifToRasLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to Sun Raster";
}
