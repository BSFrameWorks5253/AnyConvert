using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → Sun Raster.</summary>
public sealed class TiffToRasLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to Sun Raster";
}
