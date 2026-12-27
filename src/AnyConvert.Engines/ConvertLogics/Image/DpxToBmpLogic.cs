using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → BMP.</summary>
public sealed class DpxToBmpLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to BMP";
}
