using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → GIMP (XCF).</summary>
public sealed class PcdToXcfLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to GIMP (XCF)";
}
