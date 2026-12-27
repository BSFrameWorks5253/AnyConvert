using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → TIFF.</summary>
public sealed class BmpToTiffLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to TIFF";
}
