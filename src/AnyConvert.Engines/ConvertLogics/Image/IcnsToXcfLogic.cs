using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → GIMP (XCF).</summary>
public sealed class IcnsToXcfLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to GIMP (XCF)";
}
