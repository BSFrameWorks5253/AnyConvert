using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → BMP.</summary>
public sealed class WebpToBmpLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to BMP";
}
