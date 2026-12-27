using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → GIMP (XCF).</summary>
public sealed class HdrToXcfLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to GIMP (XCF)";
}
