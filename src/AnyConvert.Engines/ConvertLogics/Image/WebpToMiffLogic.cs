using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → MIFF.</summary>
public sealed class WebpToMiffLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to MIFF";
}
