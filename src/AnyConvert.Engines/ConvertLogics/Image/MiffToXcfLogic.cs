using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → GIMP (XCF).</summary>
public sealed class MiffToXcfLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to GIMP (XCF)";
}
