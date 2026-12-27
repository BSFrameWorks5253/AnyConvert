using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → AVIF.</summary>
public sealed class PngToAvifLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to AVIF";
}
