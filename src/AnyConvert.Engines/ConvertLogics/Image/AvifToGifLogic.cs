using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → GIF.</summary>
public sealed class AvifToGifLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to GIF";
}
