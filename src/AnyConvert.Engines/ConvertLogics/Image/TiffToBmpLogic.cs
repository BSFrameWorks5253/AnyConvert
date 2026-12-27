using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → BMP.</summary>
public sealed class TiffToBmpLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to BMP";
}
