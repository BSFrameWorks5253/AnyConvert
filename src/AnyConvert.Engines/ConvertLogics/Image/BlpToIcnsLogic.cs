using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → ICNS.</summary>
public sealed class BlpToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to ICNS";
}
