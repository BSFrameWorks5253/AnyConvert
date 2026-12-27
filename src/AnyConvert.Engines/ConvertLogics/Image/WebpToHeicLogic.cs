using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → HEIC.</summary>
public sealed class WebpToHeicLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to HEIC";
}
