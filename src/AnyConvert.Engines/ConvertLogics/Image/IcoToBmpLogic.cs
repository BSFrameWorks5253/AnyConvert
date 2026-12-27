using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → BMP.</summary>
public sealed class IcoToBmpLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to BMP";
}
