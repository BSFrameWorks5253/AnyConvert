using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → GIF.</summary>
public sealed class PngToGifLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to GIF";
}
