using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → WEBP.</summary>
public sealed class PngToWebpLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to WEBP";
}
