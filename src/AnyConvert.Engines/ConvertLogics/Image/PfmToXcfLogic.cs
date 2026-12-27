using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → GIMP (XCF).</summary>
public sealed class PfmToXcfLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to GIMP (XCF)";
}
