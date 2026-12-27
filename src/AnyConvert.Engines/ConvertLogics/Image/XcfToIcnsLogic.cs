using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → ICNS.</summary>
public sealed class XcfToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to ICNS";
}
