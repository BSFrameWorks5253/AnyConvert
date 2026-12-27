using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → BMP.</summary>
public sealed class AsepriteToBmpLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to BMP";
}
