using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → Sun Raster.</summary>
public sealed class FitsToRasLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to Sun Raster";
}
