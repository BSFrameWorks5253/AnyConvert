using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → GIMP (XCF).</summary>
public sealed class DpxToXcfLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to GIMP (XCF)";
}
