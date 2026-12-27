using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → TIFF.</summary>
public sealed class CalToTiffLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to TIFF";
}
