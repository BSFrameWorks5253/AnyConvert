using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → ICNS.</summary>
public sealed class TgaToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to ICNS";
}
