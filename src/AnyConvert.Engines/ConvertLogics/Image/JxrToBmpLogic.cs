using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → BMP.</summary>
public sealed class JxrToBmpLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to BMP";
}
