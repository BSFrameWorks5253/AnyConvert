using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → GIMP (XCF).</summary>
public sealed class AsepriteToXcfLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to GIMP (XCF)";
}
