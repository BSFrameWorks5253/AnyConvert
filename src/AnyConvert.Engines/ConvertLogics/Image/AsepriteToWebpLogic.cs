using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → WEBP.</summary>
public sealed class AsepriteToWebpLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to WEBP";
}
