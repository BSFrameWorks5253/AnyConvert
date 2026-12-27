using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → GIMP (XCF).</summary>
public sealed class BlpToXcfLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to GIMP (XCF)";
}
