using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → DPX.</summary>
public sealed class XcfToDpxLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to DPX";
}
