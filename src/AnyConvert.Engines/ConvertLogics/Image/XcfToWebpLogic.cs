using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → WEBP.</summary>
public sealed class XcfToWebpLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to WEBP";
}
