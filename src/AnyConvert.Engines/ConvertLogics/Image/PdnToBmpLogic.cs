using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → BMP.</summary>
public sealed class PdnToBmpLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to BMP";
}
