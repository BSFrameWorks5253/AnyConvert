using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → PNG.</summary>
public sealed class XcfToPngLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to PNG";
}
