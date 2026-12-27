using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → GIMP (XCF).</summary>
public sealed class TgaToXcfLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to GIMP (XCF)";
}
