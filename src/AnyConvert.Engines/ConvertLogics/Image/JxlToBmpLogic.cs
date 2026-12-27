using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → BMP.</summary>
public sealed class JxlToBmpLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to BMP";
}
