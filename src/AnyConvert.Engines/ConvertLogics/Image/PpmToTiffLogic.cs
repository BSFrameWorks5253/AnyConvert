using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → TIFF.</summary>
public sealed class PpmToTiffLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to TIFF";
}
