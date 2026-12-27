using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → GIMP (XCF).</summary>
public sealed class HgtToXcfLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to GIMP (XCF)";
}
