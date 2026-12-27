using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → PNG.</summary>
public sealed class WebpToPngLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to PNG";
}
