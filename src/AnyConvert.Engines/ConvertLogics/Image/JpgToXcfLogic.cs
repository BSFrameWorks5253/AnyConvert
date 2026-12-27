using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → GIMP (XCF).</summary>
public sealed class JpgToXcfLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to GIMP (XCF)";
}
