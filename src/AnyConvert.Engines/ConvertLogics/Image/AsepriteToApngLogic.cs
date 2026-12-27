using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → APNG.</summary>
public sealed class AsepriteToApngLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to APNG";
}
