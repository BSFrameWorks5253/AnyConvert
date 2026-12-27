using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → HEIC.</summary>
public sealed class BlpToHeicLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to HEIC";
}
