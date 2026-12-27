using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → MIFF.</summary>
public sealed class BlpToMiffLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to MIFF";
}
