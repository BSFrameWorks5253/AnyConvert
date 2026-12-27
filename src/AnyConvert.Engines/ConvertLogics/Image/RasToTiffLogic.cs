using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → TIFF.</summary>
public sealed class RasToTiffLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to TIFF";
}
