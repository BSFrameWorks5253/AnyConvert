using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → BMP.</summary>
public sealed class TgaToBmpLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to BMP";
}
