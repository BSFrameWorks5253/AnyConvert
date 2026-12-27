using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → GIF.</summary>
public sealed class WebpToGifLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to GIF";
}
