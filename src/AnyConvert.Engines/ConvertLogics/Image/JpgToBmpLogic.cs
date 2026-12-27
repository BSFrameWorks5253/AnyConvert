using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → BMP.</summary>
public sealed class JpgToBmpLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to BMP";
}
