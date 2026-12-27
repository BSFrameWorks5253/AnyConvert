using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → TIFF.</summary>
public sealed class FitsToTiffLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to TIFF";
}
