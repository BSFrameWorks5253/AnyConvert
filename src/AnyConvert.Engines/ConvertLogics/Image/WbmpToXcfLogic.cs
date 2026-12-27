using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → GIMP (XCF).</summary>
public sealed class WbmpToXcfLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to GIMP (XCF)";
}
