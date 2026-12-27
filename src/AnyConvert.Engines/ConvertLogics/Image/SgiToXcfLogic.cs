using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → GIMP (XCF).</summary>
public sealed class SgiToXcfLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to GIMP (XCF)";
}
