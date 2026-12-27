using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → BMP.</summary>
public sealed class AvifToBmpLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to BMP";
}
