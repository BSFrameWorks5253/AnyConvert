using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → GIF.</summary>
public sealed class XcfToGifLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to GIF";
}
