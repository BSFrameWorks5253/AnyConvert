using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → XBM.</summary>
public sealed class XcfToXbmLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to XBM";
}
