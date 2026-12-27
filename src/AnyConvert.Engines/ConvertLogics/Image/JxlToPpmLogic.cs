using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → PPM.</summary>
public sealed class JxlToPpmLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to PPM";
}
