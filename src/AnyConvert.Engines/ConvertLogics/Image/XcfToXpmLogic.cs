using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → XPM.</summary>
public sealed class XcfToXpmLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to XPM";
}
