using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → GIMP (XCF).</summary>
public sealed class ApngToXcfLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to GIMP (XCF)";
}
