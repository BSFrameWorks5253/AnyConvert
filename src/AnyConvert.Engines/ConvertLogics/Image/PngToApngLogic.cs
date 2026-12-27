using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → APNG.</summary>
public sealed class PngToApngLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to APNG";
}
