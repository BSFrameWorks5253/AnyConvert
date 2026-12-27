using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → PCX.</summary>
public sealed class BmpToPcxLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to PCX";
}
