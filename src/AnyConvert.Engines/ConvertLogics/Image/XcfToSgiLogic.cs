using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → SGI.</summary>
public sealed class XcfToSgiLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to SGI";
}
