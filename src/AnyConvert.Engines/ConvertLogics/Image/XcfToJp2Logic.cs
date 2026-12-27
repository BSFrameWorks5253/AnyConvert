using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → JPEG 2000.</summary>
public sealed class XcfToJp2Logic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to JPEG 2000";
}
