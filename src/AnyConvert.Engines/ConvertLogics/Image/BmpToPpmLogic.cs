using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → PPM.</summary>
public sealed class BmpToPpmLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to PPM";
}
