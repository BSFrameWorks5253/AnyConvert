using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → AVIF.</summary>
public sealed class BlpToAvifLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to AVIF";
}
