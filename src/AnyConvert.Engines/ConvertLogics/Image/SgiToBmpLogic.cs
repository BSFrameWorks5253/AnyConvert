using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → BMP.</summary>
public sealed class SgiToBmpLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to BMP";
}
