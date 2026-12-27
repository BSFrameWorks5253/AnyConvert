using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → QOI.</summary>
public sealed class WebpToQoiLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to QOI";
}
