using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → GIMP (XCF).</summary>
public sealed class WebpToXcfLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to GIMP (XCF)";
}
