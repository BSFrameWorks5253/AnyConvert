using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → JPEG XL.</summary>
public sealed class BlpToJxlLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to JPEG XL";
}
