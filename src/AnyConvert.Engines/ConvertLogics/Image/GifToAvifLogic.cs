using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → AVIF.</summary>
public sealed class GifToAvifLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to AVIF";
}
