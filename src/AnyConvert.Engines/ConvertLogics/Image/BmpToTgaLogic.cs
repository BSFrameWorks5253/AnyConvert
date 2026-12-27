using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → TGA.</summary>
public sealed class BmpToTgaLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to TGA";
}
