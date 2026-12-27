using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → BMP.</summary>
public sealed class PngToBmpLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to BMP";
}
