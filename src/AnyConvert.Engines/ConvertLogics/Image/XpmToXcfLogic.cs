using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → GIMP (XCF).</summary>
public sealed class XpmToXcfLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to GIMP (XCF)";
}
