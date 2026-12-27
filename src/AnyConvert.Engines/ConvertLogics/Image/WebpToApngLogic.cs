using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → APNG.</summary>
public sealed class WebpToApngLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to APNG";
}
