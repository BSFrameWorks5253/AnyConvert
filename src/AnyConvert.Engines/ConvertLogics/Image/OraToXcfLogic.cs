using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → GIMP (XCF).</summary>
public sealed class OraToXcfLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to GIMP (XCF)";
}
