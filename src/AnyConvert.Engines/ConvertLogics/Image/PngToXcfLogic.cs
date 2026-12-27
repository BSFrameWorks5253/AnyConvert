using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → GIMP (XCF).</summary>
public sealed class PngToXcfLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to GIMP (XCF)";
}
