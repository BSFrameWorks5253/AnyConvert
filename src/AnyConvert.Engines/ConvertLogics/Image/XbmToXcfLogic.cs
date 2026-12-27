using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → GIMP (XCF).</summary>
public sealed class XbmToXcfLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to GIMP (XCF)";
}
