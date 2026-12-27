using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → CUR.</summary>
public sealed class XcfToCurLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to CUR";
}
