using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → TIFF.</summary>
public sealed class BlpToTiffLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to TIFF";
}
