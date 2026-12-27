using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → TIFF.</summary>
public sealed class WebpToTiffLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to TIFF";
}
