using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → GIMP (XCF).</summary>
public sealed class GifToXcfLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to GIMP (XCF)";
}
