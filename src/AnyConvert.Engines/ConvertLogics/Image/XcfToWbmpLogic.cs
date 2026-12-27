using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → WBMP.</summary>
public sealed class XcfToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to WBMP";
}
