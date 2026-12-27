using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → MIFF.</summary>
public sealed class XcfToMiffLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to MIFF";
}
