using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → GIMP (XCF).</summary>
public sealed class MngToXcfLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to GIMP (XCF)";
}
