using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → AVIF.</summary>
public sealed class AsepriteToAvifLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to AVIF";
}
