using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → BMP.</summary>
public sealed class HdrToBmpLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to BMP";
}
