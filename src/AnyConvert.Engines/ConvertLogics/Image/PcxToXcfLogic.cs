using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → GIMP (XCF).</summary>
public sealed class PcxToXcfLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to GIMP (XCF)";
}
