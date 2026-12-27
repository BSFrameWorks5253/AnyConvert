using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → BMP.</summary>
public sealed class PpmToBmpLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to BMP";
}
