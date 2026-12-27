using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → AVIF.</summary>
public sealed class BmpToAvifLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to AVIF";
}
