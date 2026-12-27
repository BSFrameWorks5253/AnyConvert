using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → JPG.</summary>
public sealed class XcfToJpgLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to JPG";
}
