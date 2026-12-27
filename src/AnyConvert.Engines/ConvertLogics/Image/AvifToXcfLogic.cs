using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → GIMP (XCF).</summary>
public sealed class AvifToXcfLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to GIMP (XCF)";
}
