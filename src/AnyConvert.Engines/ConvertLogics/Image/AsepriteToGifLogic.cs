using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → GIF.</summary>
public sealed class AsepriteToGifLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to GIF";
}
