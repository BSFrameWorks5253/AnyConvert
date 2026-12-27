using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → AVIF.</summary>
public sealed class WebpToAvifLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to AVIF";
}
