using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → PFM.</summary>
public sealed class XcfToPfmLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to PFM";
}
