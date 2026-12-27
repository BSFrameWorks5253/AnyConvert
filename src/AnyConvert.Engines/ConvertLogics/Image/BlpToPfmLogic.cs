using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → PFM.</summary>
public sealed class BlpToPfmLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to PFM";
}
