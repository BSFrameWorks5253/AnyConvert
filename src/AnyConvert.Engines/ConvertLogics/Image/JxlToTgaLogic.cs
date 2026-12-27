using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → TGA.</summary>
public sealed class JxlToTgaLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to TGA";
}
