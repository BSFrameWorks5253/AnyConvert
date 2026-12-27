using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → BMP.</summary>
public sealed class GifToBmpLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to BMP";
}
